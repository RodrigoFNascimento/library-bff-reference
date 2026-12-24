namespace WebApi.OpenApi;

/// <summary>
/// Identifies endpoints that require the app attestation.
/// </summary>
internal sealed class AppAttestationMetadata
{
    private AppAttestationMetadata()
    {
    }

    /// <summary>
    /// Gets the shared instance.
    /// </summary>
    public static AppAttestationMetadata Instance { get; } = new();
}
