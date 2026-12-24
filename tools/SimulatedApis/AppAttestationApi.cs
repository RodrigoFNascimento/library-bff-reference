using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SimulatedApis;

/// <summary>
/// Simulates the provider that attests the app, such as Firebase App Check.
/// </summary>
/// <remarks>
/// A real provider issues a token only after Google or Apple confirms that the request comes from
/// the genuine app. This one issues a token to anyone, for any app.
/// </remarks>
public static class AppAttestationApi
{
    /// <summary>
    /// Adds the provider endpoints, which do not require the application token.
    /// </summary>
    /// <param name="app">Route builder.</param>
    public static void MapAppAttestationApi(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/app-attestation");

        group.MapPost("/token", (AttestationRequest request, AppAttestationIssuer issuer) => new
        {
            token = issuer.Issue(request.AppId),
            expiresIn = AppAttestationIssuer.LifetimeSeconds
        });

        group.MapGet("/jwks", (AppAttestationIssuer issuer) => issuer.GetPublicKeys());
    }

    /// <summary>
    /// Contains the app that asks for a token.
    /// </summary>
    /// <param name="AppId">App identifier at the provider.</param>
    public sealed record AttestationRequest(string AppId);
}

/// <summary>
/// Signs the attestation tokens with a key that changes on every run.
/// </summary>
public sealed class AppAttestationIssuer : IDisposable
{
    /// <summary>
    /// Token lifetime, in seconds.
    /// </summary>
    public const int LifetimeSeconds = 3600;

    private readonly string _keyId = Guid.NewGuid().ToString("N");

    // The key is created on first use and RSA is not thread-safe: simultaneous first uses would
    // sign with one key and publish another.
    private readonly Lock _lock = new();
    private readonly RSA _rsa = RSA.Create(keySizeInBits: 2048);

    /// <summary>
    /// Issues a token for an app.
    /// </summary>
    /// <param name="appId">App identifier at the provider.</param>
    /// <returns>The signed token.</returns>
    public string Issue(string appId)
    {
        var issuedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var header = Encode(new { alg = "RS256", typ = "JWT", kid = _keyId });
        var payload = Encode(new
        {
            iss = "simulated-app-attestation",
            aud = "library-app",
            sub = appId,
            iat = issuedAt,
            exp = issuedAt + LifetimeSeconds
        });

        return $"{header}.{payload}.{Base64Url.EncodeToString(Sign($"{header}.{payload}"))}";
    }

    /// <summary>
    /// Gets the public key that validates the tokens, in the format of RFC 7517.
    /// </summary>
    /// <returns>The key set.</returns>
    public object GetPublicKeys()
    {
        RSAParameters parameters;

        lock (_lock)
        {
            parameters = _rsa.ExportParameters(includePrivateParameters: false);
        }

        return new
        {
            keys = new[]
            {
                new
                {
                    kty = "RSA",
                    use = "sig",
                    alg = "RS256",
                    kid = _keyId,
                    n = Base64Url.EncodeToString(parameters.Modulus),
                    e = Base64Url.EncodeToString(parameters.Exponent)
                }
            }
        };
    }

    public void Dispose() => _rsa.Dispose();

    private static string Encode(object value) =>
        Base64Url.EncodeToString(JsonSerializer.SerializeToUtf8Bytes(value));

    private byte[] Sign(string content)
    {
        lock (_lock)
        {
            return _rsa.SignData(
                Encoding.ASCII.GetBytes(content),
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1);
        }
    }
}
