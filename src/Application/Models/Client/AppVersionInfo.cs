namespace Application.Models.Client;

/// <summary>
/// Contains the minimum app version for an operating system.
/// </summary>
/// <param name="OsFamily">Operating system family.</param>
/// <param name="MinimumVersion">Lowest accepted version.</param>
public sealed record AppVersionInfo(
    OperatingSystemFamily OsFamily,
    SemanticVersion MinimumVersion);
