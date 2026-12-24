using Domain.Branches;
using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Queries the library branches.
/// </summary>
public interface IBranchRepository : IHealthCheckable
{
    /// <summary>
    /// Gets the opening hours of a branch.
    /// </summary>
    /// <param name="branchId">Branch identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The opening hours by day of the week, or a failure.</returns>
    Task<Result<IReadOnlyList<OpeningHours>>> GetOpeningHoursAsync(
        string branchId,
        CancellationToken cancellationToken);
}
