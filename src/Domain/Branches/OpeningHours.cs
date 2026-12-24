namespace Domain.Branches;

/// <summary>
/// Models the opening hours of a branch on a day of the week.
/// </summary>
/// <param name="DayOfWeek">Day of the week.</param>
/// <param name="OpensAt">Opening time, absent when the branch does not open.</param>
/// <param name="ClosesAt">Closing time, absent when the branch does not open.</param>
public sealed record OpeningHours(
    DayOfWeek DayOfWeek,
    TimeOnly? OpensAt,
    TimeOnly? ClosesAt)
{
    /// <summary>
    /// Gets whether the branch stays closed all day.
    /// </summary>
    public bool IsClosed => OpensAt is null || ClosesAt is null;
}
