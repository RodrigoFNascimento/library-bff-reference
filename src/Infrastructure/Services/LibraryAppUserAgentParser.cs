using Application.Models.Client;
using Application.Services.UserAgentParser;
using System.Text.RegularExpressions;

namespace Infrastructure.Services;

/// <summary>
/// Interprets the User-Agent sent by the library app.
/// </summary>
/// <remarks>
/// The format is the same on every platform: <c>LibraryApp/1.2.3 (Android 15.0.0; build 45)</c>.
/// </remarks>
internal sealed partial class LibraryAppUserAgentParser : IUserAgentParser
{
    public UserAgentInfo? Parse(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent))
            return null;

        var match = AppRegex().Match(userAgent);

        if (!match.Success
            || !SemanticVersion.TryParse(match.Groups["app"].Value, out var appVersion)
            || !SemanticVersion.TryParse(match.Groups["osVersion"].Value, out var osVersion))
        {
            return null;
        }

        return new UserAgentInfo(
            Enum.Parse<OperatingSystemFamily>(match.Groups["os"].Value),
            appVersion!,
            match.Groups["build"].Value,
            osVersion!);
    }

    [GeneratedRegex(
        @"^LibraryApp/(?<app>[0-9]{1,8}\.[0-9]{1,8}\.[0-9]{1,8}) \((?<os>Android|iOS) (?<osVersion>[0-9]{1,8}\.[0-9]{1,8}\.[0-9]{1,8}); build (?<build>[0-9]{1,16})\)",
        RegexOptions.CultureInvariant)]
    private static partial Regex AppRegex();
}
