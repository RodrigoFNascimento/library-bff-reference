using Domain.Checkouts;
using Domain.Holds;
using Domain.Loans;
using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Accesses the circulation of the physical collection.
/// </summary>
public interface ICirculationRepository : IHealthCheckable
{
    /// <summary>
    /// Gets the member's open loans.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The open loans, or a failure.</returns>
    Task<Result<IReadOnlyList<Loan>>> GetLoansAsync(string memberId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the member's holds.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The holds, or a failure.</returns>
    Task<Result<IReadOnlyList<Hold>>> GetHoldsAsync(string memberId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the member's physical loan limit.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The limit, or a failure.</returns>
    Task<Result<LoanLimit>> GetLoanLimitAsync(string memberId, CancellationToken cancellationToken);

    /// <summary>
    /// Records the new due date of a renewed loan.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="loanId">Loan identifier.</param>
    /// <param name="newDueDate">New due date.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success when the renewal is recorded; otherwise, a failure.</returns>
    Task<Result> RenewLoanAsync(
        string memberId,
        string loanId,
        DateOnly newDueDate,
        CancellationToken cancellationToken);

    /// <summary>
    /// Requests the loan of a book, unless the member has reached the loan limit.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="bookId">Book identifier.</param>
    /// <param name="idempotencyKey">
    /// Key that identifies the checkout: repeating it returns the checkout already created.
    /// </param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The new checkout, or the existing one when the key is repeated; otherwise, a failure.</returns>
    Task<Result<Checkout>> CreateCheckoutAsync(
        string memberId,
        string bookId,
        string idempotencyKey,
        CancellationToken cancellationToken);

    /// <summary>
    /// Gets a checkout of the member.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="checkoutId">Checkout identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The checkout, or a failure.</returns>
    Task<Result<Checkout>> GetCheckoutAsync(
        string memberId,
        string checkoutId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Completes a checkout whose PIN was validated.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="checkoutId">Checkout identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success when the loan is completed; otherwise, a failure.</returns>
    Task<Result> ConfirmCheckoutAsync(
        string memberId,
        string checkoutId,
        CancellationToken cancellationToken);
}
