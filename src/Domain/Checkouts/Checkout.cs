namespace Domain.Checkouts;

/// <summary>
/// Models a member's request to borrow a physical book.
/// </summary>
/// <param name="CheckoutId">Checkout identifier.</param>
/// <param name="Status">Checkout status.</param>
public sealed record Checkout(string CheckoutId, CheckoutStatus Status)
{
    /// <summary>
    /// Gets whether the loan depends on the card PIN to be completed.
    /// </summary>
    public bool IsAwaitingPin => Status == CheckoutStatus.PinRequired;
}
