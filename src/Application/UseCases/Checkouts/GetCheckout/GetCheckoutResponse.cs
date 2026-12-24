using Domain.Checkouts;

namespace Application.UseCases.Checkouts.GetCheckout;

/// <summary>
/// Contains a checkout of the member.
/// </summary>
/// <param name="CheckoutId">Checkout identifier.</param>
/// <param name="Status">Checkout status.</param>
public sealed record GetCheckoutResponse(string CheckoutId, CheckoutStatus Status);
