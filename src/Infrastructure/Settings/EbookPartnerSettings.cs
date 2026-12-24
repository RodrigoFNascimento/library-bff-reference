using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Settings;

/// <summary>
/// Contains the settings of the SSO tokens for the e-book partner platform.
/// </summary>
internal sealed class EbookPartnerSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Sso:EbookPartner";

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
    /// Application authorized to use the token.
    /// </summary>
    [Required]
    public string AuthorizedParty { get; set; } = string.Empty;

    /// <summary>
    /// Token lifetime, in seconds.
    /// </summary>
    [Range(1, 3600)]
    public int LifetimeSeconds { get; set; }

    /// <summary>
    /// Secret used to generate the member pseudonym.
    /// </summary>
    /// <remarks>
    /// Changing this value changes the pseudonym of every member and breaks the link
    /// with the existing accounts at the partner.
    /// </remarks>
    [Required]
    public string PseudonymKey { get; set; } = string.Empty;

    /// <summary>
    /// Signing certificate.
    /// </summary>
    [ValidateObjectMembers]
    public CertificateSettings SigningCertificate { get; set; } = new();
}
