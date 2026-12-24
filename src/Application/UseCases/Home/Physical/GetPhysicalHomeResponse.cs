using Domain.Holds;
using Domain.Loans;

namespace Application.UseCases.Home.Physical;

/// <summary>
/// Groups the home screen data of the physical collection.
/// </summary>
/// <param name="HolderName">Name of the primary card holder.</param>
/// <param name="CardNumber">Primary card number.</param>
/// <param name="Limit">Loan limit.</param>
/// <param name="Loans">Loans sorted by due date.</param>
/// <param name="PendingFinesAmount">Total of pending fines.</param>
/// <param name="Holds">Holds, or <see langword="null"/> when the query is unavailable.</param>
public sealed record GetPhysicalHomeResponse(
    string HolderName,
    string CardNumber,
    LoanLimit Limit,
    IReadOnlyList<PhysicalHomeLoan> Loans,
    decimal PendingFinesAmount,
    IReadOnlyList<Hold>? Holds);

/// <summary>
/// Contains a loan shown on the home screen.
/// </summary>
/// <param name="LoanId">Loan identifier.</param>
/// <param name="Title">Book title.</param>
/// <param name="Author">Book author.</param>
/// <param name="DueDate">Due date.</param>
/// <param name="IsOverdue">Indicates whether the loan is overdue.</param>
/// <param name="CanBeRenewed">Indicates whether renewal is allowed.</param>
/// <param name="EstimatedFine">Fine accrued so far.</param>
public sealed record PhysicalHomeLoan(
    string LoanId,
    string Title,
    string Author,
    DateOnly DueDate,
    bool IsOverdue,
    bool CanBeRenewed,
    decimal EstimatedFine);
