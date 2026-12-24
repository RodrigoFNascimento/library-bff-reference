using FluentResults;
using Infrastructure.Settings;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Infrastructure.Services;

/// <summary>
/// Loads, exactly once, a certificate that signs tokens.
/// </summary>
internal sealed class SigningCertificateProvider : IDisposable
{
    private readonly Lock _lock = new();
    private readonly CertificateSettings _settings;
    private readonly TimeProvider _timeProvider;
    private X509Certificate2? _certificate;

    public SigningCertificateProvider(CertificateSettings settings, TimeProvider timeProvider)
    {
        _settings = settings;
        _timeProvider = timeProvider;
    }

    /// <summary>
    /// Gets the certificate, checking its validity and the presence of the RSA private key.
    /// </summary>
    /// <returns>The certificate, or a failure when it cannot be used.</returns>
    public Result<X509Certificate2> GetCertificate()
    {
        lock (_lock)
        {
            if (_certificate is null)
            {
                var loadResult = Load();

                if (loadResult.IsFailed)
                    return loadResult;

                _certificate = loadResult.Value;
            }
        }

        return _certificate.NotAfter.ToUniversalTime() < _timeProvider.GetUtcNow().UtcDateTime
            ? new Error("The signing certificate has expired.")
            : _certificate;
    }

    public void Dispose() => _certificate?.Dispose();

    private Result<X509Certificate2> Load()
    {
        if (_settings.UseEphemeral)
            return CreateEphemeral();

        try
        {
            var certificate = Path.GetExtension(_settings.FilePath).ToLowerInvariant() switch
            {
                ".pfx" => X509CertificateLoader.LoadPkcs12FromFile(_settings.FilePath, _settings.Password),
                ".pem" => X509Certificate2.CreateFromPemFile(_settings.FilePath),
                _ => null
            };

            if (certificate is null)
                return new Error("The signing certificate must be a .pfx or .pem file.");

            using var privateKey = certificate.GetRSAPrivateKey();

            if (privateKey is not null)
                return certificate;

            certificate.Dispose();
            return new Error("The signing certificate does not have an RSA private key.");
        }
        catch (Exception exception) when (exception
            is CryptographicException
            or IOException
            or UnauthorizedAccessException)
        {
            return new Error("The signing certificate could not be read.").CausedBy(exception);
        }
    }

    private X509Certificate2 CreateEphemeral()
    {
        using var rsa = RSA.Create(2048);
        var request = new CertificateRequest(
            "CN=library-bff-development",
            rsa,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1);
        var now = _timeProvider.GetUtcNow();

        return request.CreateSelfSigned(now.AddMinutes(-5), now.AddDays(30));
    }
}
