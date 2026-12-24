namespace Infrastructure.Services;

/// <summary>
/// Groups the names of the application feature flags.
/// </summary>
public static class FeatureFlags
{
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
