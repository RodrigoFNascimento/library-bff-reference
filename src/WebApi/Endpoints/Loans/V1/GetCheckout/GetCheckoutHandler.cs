using Application.Messaging;
using Application.UseCases.Checkouts.GetCheckout;
using FluentResults.HttpMapping.Execution;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApi.Extensions;

namespace WebApi.Endpoints.Loans.V1.GetCheckout;

/// <summary>
/// Adapts the checkout query to the HTTP contract.
/// </summary>
internal static class GetCheckoutHandler
{
    /// <summary>
    /// Queries the checkout and converts the result to HTTP.
    /// </summary>
    /// <param name="checkoutId">Checkout identifier.</param>
    /// <param name="user">Authenticated identity.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        [FromRoute(Name = "checkoutId")] string checkoutId,
        ClaimsPrincipal user,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        var getCheckoutResult = await sender.Send(
            new GetCheckoutRequest(user.GetMemberId(), checkoutId),
            cancellationToken);

        return httpResultMapper.Map(getCheckoutResult.Map(response =>
            CheckoutResponseMapper.Map(response.CheckoutId, response.Status)));
    }
}
