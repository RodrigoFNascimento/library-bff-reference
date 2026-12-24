namespace SimulatedApis;

/// <summary>
/// Blocks a card temporarily after consecutive invalid PINs.
/// </summary>
public sealed class PinAttempts
{
    /// <summary>
    /// Number of consecutive invalid PINs that blocks the card.
    /// </summary>
    public const int MaximumFailures = 5;

    // Short, so that it does not get in the way of local tests. A real API should block for longer.
    private static readonly TimeSpan _blockDuration = TimeSpan.FromMinutes(1);

    private readonly Dictionary<string, (int Failures, DateTime BlockedUntil)> _cards = [];
    private readonly Lock _lock = new();

    /// <summary>
    /// Registers an attempt, unless the card is blocked.
    /// </summary>
    /// <param name="cardNumber">Card number.</param>
    /// <param name="matches">Indicates whether the PIN is correct.</param>
    /// <returns><see langword="false"/> when the card is blocked, even if the PIN is correct.</returns>
    public bool TryRegister(string cardNumber, bool matches)
    {
        lock (_lock)
        {
            var (failures, blockedUntil) = _cards.GetValueOrDefault(cardNumber);

            if (DateTime.UtcNow < blockedUntil)
                return false;

            if (matches)
                _cards.Remove(cardNumber);
            else if (failures + 1 < MaximumFailures)
                _cards[cardNumber] = (failures + 1, default);
            else
                _cards[cardNumber] = (0, DateTime.UtcNow + _blockDuration);

            return true;
        }
    }
}
