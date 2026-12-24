using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.Branches;

/// <summary>
/// Contains the opening hours of a branch received from the branch API.
/// </summary>
/// <param name="DayOfWeek">Day of the week, from 0 (Sunday) to 6 (Saturday).</param>
/// <param name="OpensAt">Opening time, if any.</param>
/// <param name="ClosesAt">Closing time, if any.</param>
internal sealed record OpeningHoursApiResponse(
    [property: JsonPropertyName("dayOfWeek")]
    int DayOfWeek,

    [property: JsonPropertyName("opensAt")]
    TimeOnly? OpensAt = null,

    [property: JsonPropertyName("closesAt")]
    TimeOnly? ClosesAt = null);
