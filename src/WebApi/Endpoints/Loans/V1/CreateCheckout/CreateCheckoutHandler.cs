using Application.Constants;
using Application.Messaging;
using Application.Reasons;
using FluentResults;
using FluentResults.HttpMapping.Execution;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using WebApi.Constants;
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
    /// <param name="idempotencyKey">Key that identifies the checkout when the request is repeated.</param>
    /// <param name="request">Checkout data.</param>
    /// <param name="user">Authenticated identity.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        [FromHeader(Name = HttpHeaderNames.IdempotencyKey)]
        [Display(Name = HttpHeaderNames.IdempotencyKey)]
        [Description("Unique key of the checkout, such as a UUID. Send the same key when repeating the request.")]
        [Required(ErrorMessage = ValidationErrorMessages.Required)]
        [RegularExpression("^[A-Za-z0-9_-]{16,64}$", ErrorMessage = ValidationErrorMessages.InvalidFormat)]
        string? idempotencyKey,
        CreateCheckoutRequest request,
        ClaimsPrincipal user,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        // The native validation ignores null parameters, so [Required] only documents a missing header.
        if (string.IsNullOrEmpty(idempotencyKey))
            return httpResultMapper.Map(Result.Fail(new ValidationError(
                HttpHeaderNames.IdempotencyKey,
                $"The '{HttpHeaderNames.IdempotencyKey}' header is required.")));

        // The member comes from the token, never from the request body.
        var applicationRequest = new Application.UseCases.Checkouts.CreateCheckout.CreateCheckoutRequest(
            user.GetMemberId(),
            request.BookId,
            idempotencyKey);

        var createCheckoutResult = await sender.Send(applicationRequest, cancellationToken);

        return httpResultMapper.Map(createCheckoutResult.Map(response =>
            CheckoutResponseMapper.Map(response.CheckoutId, response.Status)));
    }
}
