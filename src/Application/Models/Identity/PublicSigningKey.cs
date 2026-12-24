namespace Application.Models.Identity;

/// <summary>
/// Contains the public part of an RSA key that signs access tokens.
/// </summary>
/// <param name="KeyId">Key identifier, also present in the token header.</param>
/// <param name="Algorithm">Signature algorithm.</param>
/// <param name="Modulus">RSA modulus, in Base64Url.</param>
/// <param name="Exponent">RSA exponent, in Base64Url.</param>
public sealed record PublicSigningKey(
    string KeyId,
    string Algorithm,
    string Modulus,
    string Exponent);
