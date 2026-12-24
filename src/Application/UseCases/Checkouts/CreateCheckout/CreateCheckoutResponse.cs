using Domain.Checkouts;

namespace Application.UseCases.Checkouts.CreateCheckout;

/// <summary>
/// Contains the created checkout.
/// </summary>
/// <param name="CheckoutId">Checkout identifier.</param>
/// <param name="Status">Checkout status.</param>
public sealed record CreateCheckoutResponse(string CheckoutId, CheckoutStatus Status);
