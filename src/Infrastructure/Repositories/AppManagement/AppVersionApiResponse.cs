using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.AppManagement;

/// <summary>
/// Contains the minimum version configured for an operating system.
/// </summary>
/// <param name="Platform">Operating system name.</param>
/// <param name="MinimumVersion">Lowest accepted version.</param>
internal sealed record AppVersionApiResponse(
    [property: JsonPropertyName("platform")]
    string Platform,

    [property: JsonPropertyName("minimumVersion")]
    string MinimumVersion);
