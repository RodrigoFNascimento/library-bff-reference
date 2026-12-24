using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Settings;

/// <summary>
/// Contains the settings of the library itself.
/// </summary>
internal sealed class LibrarySettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Library";

    /// <summary>
    /// IANA identifier of the time zone that defines the current date, such as
    /// <c>America/New_York</c>.
    /// </summary>
    [Required]
    public string TimeZone { get; set; } = string.Empty;

    /// <summary>
    /// Checks whether <see cref="TimeZone"/> exists in the operating system.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when the time zone exists; otherwise, <see langword="false"/>.
    /// </returns>
    public bool HasKnownTimeZone() => TimeZoneInfo.TryFindSystemTimeZoneById(TimeZone, out _);
}
