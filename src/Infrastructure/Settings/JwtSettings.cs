using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Settings;

/// <summary>
/// Contains the settings of the API access tokens.
/// </summary>
internal sealed class JwtSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Jwt";

    /// <summary>
    /// Token issuer.
    /// </summary>
    [Required]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// API that accepts the tokens.
    /// </summary>
    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Token lifetime, in seconds.
    /// </summary>
    [Range(60, 86400)]
    public int LifetimeSeconds { get; set; }

    /// <summary>
    /// Certificate that signs the tokens.
    /// </summary>
    [ValidateObjectMembers]
    public CertificateSettings SigningCertificate { get; set; } = new();

    /// <summary>
    /// Paths of the public certificates, in PEM or DER, whose tokens are also accepted.
    /// </summary>
    /// <remarks>
    /// Used to replace <see cref="SigningCertificate"/> without invalidating the tokens in use.
    /// </remarks>
    public string[] AdditionalPublicCertificates { get; set; } = [];
}
