using Application.Messaging;
using Application.RequestPolicies;
using FluentResults;

namespace Application.UseCases.Checkouts.ConfirmCheckout;

/// <summary>
/// Confirms a checkout with the PIN.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
/// <param name="CheckoutId">Checkout identifier.</param>
/// <param name="Pin">Primary card PIN.</param>
public sealed record ConfirmCheckoutRequest(
    string MemberId,
    string CheckoutId,
    string Pin)
    : RequiresPin(MemberId, Pin), IRequest<Result>;
