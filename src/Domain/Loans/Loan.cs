namespace Domain.Loans;

/// <summary>
/// Models the loan of a physical book.
/// </summary>
/// <param name="LoanId">Loan identifier.</param>
/// <param name="Title">Book title.</param>
/// <param name="Author">Book author.</param>
/// <param name="DueDate">Last day to return the book without a fine.</param>
/// <param name="RenewalCount">Number of renewals already made.</param>
/// <param name="IsReservedByAnotherMember">Indicates whether another member is waiting for the book.</param>
public sealed record Loan(
    string LoanId,
    string Title,
    string Author,
    DateOnly DueDate,
    int RenewalCount,
    bool IsReservedByAnotherMember)
{
    /// <summary>
    /// Maximum number of renewals of the same loan.
    /// </summary>
    public const int MaximumRenewals = 2;

    /// <summary>
    /// Days added to the due date on each renewal.
    /// </summary>
    public const int RenewalPeriodInDays = 14;

    /// <summary>
    /// Fine charged per day overdue.
    /// </summary>
    public const decimal DailyFine = 0.50m;

    /// <summary>
    /// Maximum fine for a loan.
    /// </summary>
    public const decimal MaximumFine = 20m;

    /// <summary>
    /// Number of renewals still allowed by the limit.
    /// </summary>
    public int RemainingRenewals => Math.Max(MaximumRenewals - RenewalCount, 0);

    /// <summary>
    /// Checks whether the due date has passed.
    /// </summary>
    /// <param name="today">Reference date.</param>
    /// <returns><see langword="true"/> if the loan is overdue; otherwise, <see langword="false"/>.</returns>
    public bool IsOverdue(DateOnly today) => today > DueDate;

    /// <summary>
    /// Calculates the accrued overdue fine, capped at <see cref="MaximumFine"/>.
    /// </summary>
    /// <param name="today">Reference date.</param>
    /// <returns>The fine amount, or zero when the loan is not overdue.</returns>
    public decimal CalculateFine(DateOnly today)
    {
        if (!IsOverdue(today))
            return 0m;

        var overdueDays = today.DayNumber - DueDate.DayNumber;

        return Math.Min(overdueDays * DailyFine, MaximumFine);
    }

    /// <summary>
    /// Gets the reason that prevents renewal.
    /// </summary>
    /// <param name="today">Reference date.</param>
    /// <returns>The refusal reason, or <see langword="null"/> when renewal is allowed.</returns>
    public RenewalRefusal? GetRenewalRefusal(DateOnly today)
    {
        if (IsOverdue(today))
            return RenewalRefusal.Overdue;

        if (RenewalCount >= MaximumRenewals)
            return RenewalRefusal.LimitReached;

        return IsReservedByAnotherMember
            ? RenewalRefusal.ReservedByAnotherMember
            : null;
    }

    /// <summary>
    /// Calculates the new due date after a renewal.
    /// </summary>
    /// <returns>The current due date plus <see cref="RenewalPeriodInDays"/>.</returns>
    public DateOnly GetRenewedDueDate() => DueDate.AddDays(RenewalPeriodInDays);

    /// <summary>
    /// Checks whether the current due date is the result of renewing the loan from another one.
    /// </summary>
    /// <param name="previousDueDate">Due date before the renewal.</param>
    /// <returns><see langword="true"/> if that renewal was already made; otherwise, <see langword="false"/>.</returns>
    public bool WasRenewedFrom(DateOnly previousDueDate) =>
        RenewalCount > 0 && DueDate.AddDays(-RenewalPeriodInDays) == previousDueDate;
}
