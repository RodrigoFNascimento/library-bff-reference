namespace Infrastructure.Services;

/// <summary>
/// Groups the names of the application feature flags.
/// </summary>
internal static class FeatureFlags
{
    /// <summary>
    /// Validates the card PIN in operations that require it.
    /// </summary>
    public const string PinValidation = "PinValidation";

    /// <summary>
    /// Adds application data to spans.
    /// </summary>
    public const string TelemetryEnrichment = "TelemetryEnrichment";
}
