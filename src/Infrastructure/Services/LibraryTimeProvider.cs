using Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

/// <summary>
/// Provides the system time in the time zone of the library, regardless of the server time zone.
/// </summary>
internal sealed class LibraryTimeProvider : TimeProvider
{
    public LibraryTimeProvider(IOptions<LibrarySettings> options) =>
        LocalTimeZone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZone);

    public override TimeZoneInfo LocalTimeZone { get; }
}
