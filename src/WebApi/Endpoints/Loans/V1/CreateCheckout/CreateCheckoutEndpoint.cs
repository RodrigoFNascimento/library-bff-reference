namespace WebApi.Endpoints.Loans.V1.CreateCheckout;

/// <summary>
/// Exposes checkout creation.
/// </summary>
internal sealed class CreateCheckoutEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/checkouts", CreateCheckoutHandler.Handle)
            .WithName("CreateCheckout")
            .WithSummary("Requests the loan of a book.")
            .WithDescription("Returns the checkout status. When it is \"pin-required\", confirm the checkout with the PIN. "
                + "Repeating the request with the same key returns the checkout already created.")
            .Produces<CheckoutResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        return app;
    }
}
