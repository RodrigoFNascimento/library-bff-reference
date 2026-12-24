using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Branches.V1.GetOpeningHours;

/// <summary>
/// Contains the opening hours on a day of the week.
/// </summary>
public sealed record OpeningHoursResponse
{
    /// <summary>
    /// Gets the day of the week.
    /// </summary>
    [Description("Day of the week, from 0 (Sunday) to 6 (Saturday).")]
    [JsonPropertyName("dayOfWeek")]
    public required int DayOfWeek { get; init; }

    /// <summary>
    /// Gets whether the branch does not open.
    /// </summary>
    [Description("Indicates whether the branch stays closed on that day.")]
    [JsonPropertyName("closed")]
    public required bool IsClosed { get; init; }

    /// <summary>
    /// Gets the opening time.
    /// </summary>
    [Description("Opening time, omitted when the branch does not open.")]
    [JsonPropertyName("opensAt")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TimeOnly? OpensAt { get; init; }

    /// <summary>
    /// Gets the closing time.
    /// </summary>
    [Description("Closing time, omitted when the branch does not open.")]
    [JsonPropertyName("closesAt")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TimeOnly? ClosesAt { get; init; }
}
