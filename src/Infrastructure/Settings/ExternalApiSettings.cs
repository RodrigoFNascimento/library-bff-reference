using Microsoft.Extensions.Http.Resilience;
using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Settings;

/// <summary>
/// Contains the settings of a downstream API.
/// </summary>
/// <remarks>
/// Each API uses a named instance, made up of the <c>Defaults</c> section
/// and the API-specific values.
/// </remarks>
internal sealed class ExternalApiSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "ExternalApis";

    /// <summary>
    /// Base address, ending with a slash.
    /// </summary>
    [Required]
    [RegularExpression("^https?://.+/$", ErrorMessage = "The URL must be absolute and end with a slash.")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Timeouts, retries, and circuit breaker.
    /// </summary>
    public HttpStandardResilienceOptions Resilience { get; set; } = new();
}
