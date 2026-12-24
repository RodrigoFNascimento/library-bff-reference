using Domain.Loans;
using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Accesses the digital collection.
/// </summary>
public interface IDigitalLibraryRepository : IHealthCheckable
{
    /// <summary>
    /// Gets the member's digital loans.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The digital loans, or a failure.</returns>
    Task<Result<IReadOnlyList<DigitalLoan>>> GetLoansAsync(string memberId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the member's digital loan limit.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The limit, or a failure.</returns>
    Task<Result<LoanLimit>> GetLoanLimitAsync(string memberId, CancellationToken cancellationToken);
}
