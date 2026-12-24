using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Settings;

/// <summary>
/// Contains the settings of the provider that attests the app.
/// </summary>
internal sealed class AppAttestationSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "AppAttestation";

    /// <summary>
    /// Address of the provider public keys, which must use HTTPS outside development.
    /// </summary>
    [Required]
    [Url]
    public string JwksUrl { get; set; } = string.Empty;

    /// <summary>
    /// Token issuer.
    /// </summary>
    [Required]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Token audience.
    /// </summary>
    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Identifiers, at the provider, of the apps that can use the API.
    /// </summary>
    [Required]
    [MinLength(1)]
    public string[] AppIds { get; set; } = [];
}
