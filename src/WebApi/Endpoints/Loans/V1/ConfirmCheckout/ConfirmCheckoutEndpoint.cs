namespace WebApi.Endpoints.Loans.V1.ConfirmCheckout;

/// <summary>
/// Exposes the confirmation of a checkout with the PIN.
/// </summary>
internal sealed class ConfirmCheckoutEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/checkouts/{checkoutId}/confirmation", ConfirmCheckoutHandler.Handle)
            .WithName("ConfirmCheckout")
            .WithSummary("Confirms a checkout with the PIN.")
            .WithDescription("Completes the loan when the checkout status is \"pin-required\".")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        return app;
    }
}
