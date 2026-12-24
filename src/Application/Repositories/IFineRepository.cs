using Domain.Fines;
using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Queries the members' fines.
/// </summary>
public interface IFineRepository : IHealthCheckable
{
    /// <summary>
    /// Gets the member's pending fines.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The pending fines, or a failure.</returns>
    Task<Result<IReadOnlyList<Fine>>> GetPendingFinesAsync(string memberId, CancellationToken cancellationToken);
}
