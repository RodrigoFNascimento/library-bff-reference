using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Discovery.GetJwks;

/// <summary>
/// Contains an RSA public key.
/// </summary>
/// <param name="KeyType">Algorithm family.</param>
/// <param name="Use">Purpose of the key.</param>
/// <param name="KeyId">Key identifier.</param>
/// <param name="Algorithm">Algorithm the key is intended for.</param>
/// <param name="Modulus">RSA modulus.</param>
/// <param name="Exponent">RSA exponent.</param>
public sealed record JsonWebKeyResponse(
    [property: JsonPropertyName("kty")]
    [property: Description("Algorithm family.")]
    string KeyType,

    [property: JsonPropertyName("use")]
    [property: Description("Purpose of the key: \"sig\" for signatures.")]
    string Use,

    [property: JsonPropertyName("kid")]
    [property: Description("Key identifier, also present in the token header.")]
    string KeyId,

    [property: JsonPropertyName("alg")]
    [property: Description("Algorithm the key is intended for.")]
    string Algorithm,

    [property: JsonPropertyName("n")]
    [property: Description("RSA modulus, in Base64Url.")]
    string Modulus,

    [property: JsonPropertyName("e")]
    [property: Description("RSA exponent, in Base64Url.")]
    string Exponent);
