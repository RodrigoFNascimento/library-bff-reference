namespace Infrastructure.Settings;

/// <summary>
/// Contains the settings for reading a certificate.
/// </summary>
internal sealed class CertificateSettings
{
    /// <summary>
    /// Path of the <c>.pfx</c> or <c>.pem</c> file.
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// File password, if any.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Indicates whether a temporary certificate must be created in memory.
    /// </summary>
    /// <remarks>
    /// Intended only for local development, because the key changes on every run.
    /// </remarks>
    public bool UseEphemeral { get; set; }
}
