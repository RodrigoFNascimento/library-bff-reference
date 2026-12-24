using FluentResults.HttpMapping.Execution;
using MediatR;
using System.Security.Claims;
using WebApi.Extensions;

namespace WebApi.Endpoints.Loans.V1.CreateCheckout;

/// <summary>
/// Adapts checkout creation to the HTTP contract.
/// </summary>
internal static class CreateCheckoutHandler
{
    /// <summary>
    /// Creates the checkout and converts the result to HTTP.
    /// </summary>
    /// <param name="request">Checkout data.</param>
    /// <param name="user">Authenticated identity.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        CreateCheckoutRequest request,
        ClaimsPrincipal user,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        // The member comes from the token, never from the request body.
        var applicationRequest = new Application.UseCases.Checkouts.CreateCheckout.CreateCheckoutRequest(
            user.GetMemberId(),
            request.BookId);

        var createCheckoutResult = await sender.Send(applicationRequest, cancellationToken);

        return httpResultMapper.Map(createCheckoutResult.Map(response =>
            CheckoutResponseMapper.Map(response.CheckoutId, response.Status)));
    }
}
