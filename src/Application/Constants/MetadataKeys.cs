namespace Application.Constants;

/// <summary>
/// Defines the keys used to enrich logs, spans, and errors.
/// </summary>
/// <remarks>
/// The keys follow the
/// <see href="https://opentelemetry.io/docs/specs/semconv/general/naming/">OpenTelemetry naming convention</see>.
/// </remarks>
public static class MetadataKeys
{
    /// <summary>
    /// Client app build identifier.
    /// </summary>
    public const string ClientAppBuild = "client.app.build";

    /// <summary>
    /// Client app version.
    /// </summary>
    public const string ClientAppVersion = "client.app.version";

    /// <summary>
    /// Client operating system family.
    /// </summary>
    public const string ClientOsType = "client.os.type";

    /// <summary>
    /// Client operating system version.
    /// </summary>
    public const string ClientOsVersion = "client.os.version";

    /// <summary>
    /// HTTP status of a downstream API response.
    /// </summary>
    public const string ResponseStatusCode = "downstream.response.status_code";

    /// <summary>
    /// Member session identifier.
    /// </summary>
    public const string SessionId = "session.id";

    /// <summary>
    /// Authenticated member identifier.
    /// </summary>
    public const string UserId = "user.id";
}
