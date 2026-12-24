namespace Application.Constants;

/// <summary>
/// Defines the names of the HTTP headers used by the application.
/// </summary>
public static class HttpHeaderNames
{
    /// <summary>
    /// Contains the token that proves the request comes from the genuine app.
    /// </summary>
    public const string ClientAttestation = "Client-Attestation";

    /// <summary>
    /// Identifies the client app platform.
    /// </summary>
    public const string ClientPlatform = "Client-Platform";

    /// <summary>
    /// Identifies the client app version.
    /// </summary>
    public const string ClientVersion = "Client-Version";

    /// <summary>
    /// Identifies an operation that must take effect only once, even when the request is repeated.
    /// </summary>
    public const string IdempotencyKey = "Idempotency-Key";
}
