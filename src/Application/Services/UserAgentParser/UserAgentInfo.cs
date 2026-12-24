using Application.Models.Client;

namespace Application.Services.UserAgentParser;

/// <summary>
/// Contains the data extracted from the app User-Agent.
/// </summary>
/// <param name="OsFamily">Operating system family.</param>
/// <param name="AppVersion">App version.</param>
/// <param name="Build">Build number.</param>
/// <param name="OsVersion">Operating system version.</param>
public sealed record UserAgentInfo(
    OperatingSystemFamily OsFamily,
    SemanticVersion AppVersion,
    string Build,
    SemanticVersion OsVersion);
