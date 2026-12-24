namespace Infrastructure.Services;

/// <summary>
/// Groups the names of the application feature flags.
/// </summary>
public static class FeatureFlags
{
    /// <summary>
    /// Requires proof that the request comes from the genuine app in operations that start or renew a session.
    /// </summary>
    public const string AppAttestation = "AppAttestation";

    /// <summary>
    /// Allows issuing SSO tokens for the e-book partner platform.
    /// </summary>
    public const string EbookPartnerSso = "EbookPartnerSso";

    /// <summary>
    /// Validates the card PIN in operations that require it.
    /// </summary>
    public const string PinValidation = "PinValidation";

    /// <summary>
    /// Adds application data to spans.
    /// </summary>
    public const string TelemetryEnrichment = "TelemetryEnrichment";
}
