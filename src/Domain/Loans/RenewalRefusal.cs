namespace Domain.Loans;

/// <summary>
/// Defines the reasons that prevent the renewal of a loan.
/// </summary>
public enum RenewalRefusal
{
    /// <summary>
    /// The due date has already passed.
    /// </summary>
    Overdue,

    /// <summary>
    /// The maximum number of renewals was reached.
    /// </summary>
    LimitReached,

    /// <summary>
    /// Another member placed a hold on the book.
    /// </summary>
    ReservedByAnotherMember
}
