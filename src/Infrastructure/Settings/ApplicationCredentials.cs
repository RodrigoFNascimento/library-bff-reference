using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Settings;

/// <summary>
/// Contains the application credentials for the downstream APIs.
/// </summary>
internal sealed class ApplicationCredentials
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "ApplicationCredentials";

    /// <summary>
    /// Application identifier.
    /// </summary>
    [Required]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Application password.
    /// </summary>
    [Required]
    public string Password { get; set; } = string.Empty;
}
