namespace Domain.Checkouts;

/// <summary>
/// Defines the status of a checkout.
/// </summary>
public enum CheckoutStatus
{
    /// <summary>
    /// The book was lent to the member.
    /// </summary>
    Approved,

    /// <summary>
    /// The member must provide the card PIN to complete the loan.
    /// </summary>
    PinRequired,

    /// <summary>
    /// The book cannot be lent.
    /// </summary>
    Denied
}
