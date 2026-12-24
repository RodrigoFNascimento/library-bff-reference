using Domain.Members;
using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Queries the member registry.
/// </summary>
public interface IMemberRepository : IHealthCheckable
{
    /// <summary>
    /// Gets the member's library cards.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cards, or a failure.</returns>
    Task<Result<IReadOnlyList<LibraryCard>>> GetLibraryCardsAsync(
        string memberId,
        CancellationToken cancellationToken);
}
