using Application.Models.Identity;
using Application.Services.SigningKeys;
using FluentResults;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;

namespace Infrastructure.Services;

/// <summary>
/// Extracts the public key from the certificate that signs the access tokens.
/// </summary>
internal sealed class PublicSigningKeyProvider : IPublicSigningKeyProvider
{
    private readonly SigningCertificateProvider _certificateProvider;

    public PublicSigningKeyProvider(
        [FromKeyedServices(JwtSettings.SectionName)] SigningCertificateProvider certificateProvider) =>
        _certificateProvider = certificateProvider;

    public Result<PublicSigningKey> GetPublicKey() =>
        _certificateProvider.GetCertificate().Map(CreatePublicKey);

    private static PublicSigningKey CreatePublicKey(X509Certificate2 certificate)
    {
        // The provider accepts only certificates with an RSA key.
        using var publicKey = certificate.GetRSAPublicKey()!;
        var parameters = publicKey.ExportParameters(includePrivateParameters: false);

        return new PublicSigningKey(
            new X509SecurityKey(certificate).KeyId,
            SecurityAlgorithms.RsaSha256,
            Base64UrlEncoder.Encode(parameters.Modulus),
            Base64UrlEncoder.Encode(parameters.Exponent));
    }
}
