using FluentResults;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Infrastructure.Services;

/// <summary>
/// Gathers the certificates whose access tokens are accepted.
/// </summary>
/// <remarks>
/// Besides the certificate that signs the tokens, contains the ones that are about to replace it or
/// were recently replaced, so that the signing key can change without invalidating tokens in use.
/// </remarks>
internal sealed class AccessTokenKeyRing : IDisposable
{
    private readonly Lock _lock = new();
    private readonly string[] _paths;
    private readonly SigningCertificateProvider _signingCertificateProvider;
    private List<X509Certificate2>? _additionalCertificates;

    public AccessTokenKeyRing(
        [FromKeyedServices(JwtSettings.SectionName)] SigningCertificateProvider signingCertificateProvider,
        IOptions<JwtSettings> options)
    {
        _signingCertificateProvider = signingCertificateProvider;
        _paths = options.Value.AdditionalPublicCertificates;
    }

    /// <summary>
    /// Gets the accepted certificates, starting with the one that signs the tokens.
    /// </summary>
    /// <returns>The certificates, without repetition, or a failure when any of them cannot be used.</returns>
    public Result<IReadOnlyList<X509Certificate2>> GetCertificates()
    {
        var getCertificateResult = _signingCertificateProvider.GetCertificate();

        if (getCertificateResult.IsFailed)
            return getCertificateResult.ToResult();

        lock (_lock)
        {
            if (_additionalCertificates is null)
            {
                var loadResult = LoadAdditionalCertificates();

                if (loadResult.IsFailed)
                    return loadResult.ToResult();

                _additionalCertificates = loadResult.Value;
            }
        }

        List<X509Certificate2> certificates =
        [
            .. _additionalCertificates
                .Prepend(getCertificateResult.Value)
                .DistinctBy(certificate => certificate.Thumbprint)
        ];

        return certificates;
    }

    public void Dispose() => _additionalCertificates?.ForEach(certificate => certificate.Dispose());

    private Result<List<X509Certificate2>> LoadAdditionalCertificates()
    {
        List<X509Certificate2> certificates = [];

        foreach (var path in _paths)
        {
            var loadResult = LoadPublicCertificate(path);

            if (loadResult.IsFailed)
            {
                certificates.ForEach(certificate => certificate.Dispose());
                return loadResult.ToResult();
            }

            certificates.Add(loadResult.Value);
        }

        return certificates;
    }

    private static Result<X509Certificate2> LoadPublicCertificate(string path)
    {
        try
        {
            var certificate = X509CertificateLoader.LoadCertificateFromFile(path);
            using var publicKey = certificate.GetRSAPublicKey();

            if (publicKey is not null)
                return certificate;

            certificate.Dispose();
            return new Error("An additional public certificate does not have an RSA key.");
        }
        catch (Exception exception) when (exception
            is CryptographicException
            or IOException
            or UnauthorizedAccessException)
        {
            return new Error("An additional public certificate could not be read.").CausedBy(exception);
        }
    }
}
