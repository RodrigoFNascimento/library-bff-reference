namespace Domain.Holds;

/// <summary>
/// Models the hold on a physical book.
/// </summary>
/// <param name="HoldId">Hold identifier.</param>
/// <param name="Title">Book title.</param>
/// <param name="QueuePosition">Queue position; zero when the book is awaiting pickup.</param>
/// <param name="PickupDeadline">Last day for pickup, when available.</param>
public sealed record Hold(
    string HoldId,
    string Title,
    int QueuePosition,
    DateOnly? PickupDeadline)
{
    /// <summary>
    /// Gets whether the held book can already be picked up.
    /// </summary>
    public bool IsReadyForPickup => QueuePosition == 0;
}
