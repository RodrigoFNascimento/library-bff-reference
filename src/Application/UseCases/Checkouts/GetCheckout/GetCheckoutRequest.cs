using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Checkouts.GetCheckout;

/// <summary>
/// Requests a checkout of the member.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
/// <param name="CheckoutId">Checkout identifier.</param>
public sealed record GetCheckoutRequest(string MemberId, string CheckoutId)
    : IRequest<Result<GetCheckoutResponse>>;
