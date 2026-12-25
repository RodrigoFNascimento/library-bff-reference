using Application.Models.Identity;
using Application.Services.SigningKeys;
using FluentResults;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;

namespace Infrastructure.Services;

/// <summary>
/// Extracts the public keys from the certificates whose access tokens are accepted.
/// </summary>
internal sealed class PublicSigningKeyProvider : IPublicSigningKeyProvider
{
    private readonly AccessTokenKeyRing _keyRing;

    public PublicSigningKeyProvider(AccessTokenKeyRing keyRing) => _keyRing = keyRing;

    public Result<IReadOnlyList<PublicSigningKey>> GetPublicKeys() =>
        _keyRing.GetCertificates().Map<IReadOnlyList<PublicSigningKey>>(certificates =>
            [.. certificates.Select(CreatePublicKey)]);

    private static PublicSigningKey CreatePublicKey(X509Certificate2 certificate)
    {
        // The key ring accepts only certificates with an RSA key.
        using var publicKey = certificate.GetRSAPublicKey()!;
        var parameters = publicKey.ExportParameters(includePrivateParameters: false);

        return new PublicSigningKey(
            new X509SecurityKey(certificate).KeyId,
            SecurityAlgorithms.RsaSha256,
            Base64UrlEncoder.Encode(parameters.Modulus),
            Base64UrlEncoder.Encode(parameters.Exponent));
    }
}
