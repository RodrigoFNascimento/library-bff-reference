using Application.Messaging;
using Application.UseCases.Checkouts.ConfirmCheckout;
using FluentResults.HttpMapping.Execution;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApi.Extensions;

namespace WebApi.Endpoints.Loans.V1.ConfirmCheckout;

/// <summary>
/// Adapts the checkout confirmation to the HTTP contract.
/// </summary>
internal static class ConfirmCheckoutHandler
{
    /// <summary>
    /// Confirms the checkout and converts the result to HTTP.
    /// </summary>
    /// <param name="checkoutId">Checkout identifier.</param>
    /// <param name="request">Member PIN.</param>
    /// <param name="user">Authenticated identity.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        [FromRoute(Name = "checkoutId")] string checkoutId,
        PinRequest request,
        ClaimsPrincipal user,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        var confirmCheckoutResult = await sender.Send(
            new ConfirmCheckoutRequest(user.GetMemberId(), checkoutId, request.Pin),
            cancellationToken);

        return httpResultMapper.Map(confirmCheckoutResult);
    }
}
