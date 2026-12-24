using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Accesses the service that stores the card PINs.
/// </summary>
public interface IPinRepository : IHealthCheckable
{
    /// <summary>
    /// Checks the PIN of a card.
    /// </summary>
    /// <param name="cardNumber">Full card number.</param>
    /// <param name="pin">Provided PIN.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success when the PIN is valid; otherwise, a failure.</returns>
    Task<Result> AuthenticateAsync(string cardNumber, string pin, CancellationToken cancellationToken);
}
