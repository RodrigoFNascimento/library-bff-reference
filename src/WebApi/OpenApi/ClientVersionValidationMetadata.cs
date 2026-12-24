namespace WebApi.OpenApi;

/// <summary>
/// Identifies endpoints that require a minimum app version.
/// </summary>
internal sealed class ClientVersionValidationMetadata
{
    private ClientVersionValidationMetadata()
    {
    }

    /// <summary>
    /// Gets the shared instance.
    /// </summary>
    public static ClientVersionValidationMetadata Instance { get; } = new();
}
