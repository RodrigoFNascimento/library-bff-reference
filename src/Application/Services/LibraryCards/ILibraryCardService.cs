using Domain.Members;
using FluentResults;

namespace Application.Services.LibraryCards;

/// <summary>
/// Selects the cards used in member operations.
/// </summary>
public interface ILibraryCardService
{
    /// <summary>
    /// Gets the member's primary card.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The primary card, or a failure when no card is eligible.</returns>
    Task<Result<LibraryCard>> GetPrimaryCardAsync(string memberId, CancellationToken cancellationToken);
}
