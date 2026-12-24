namespace WebApi.Endpoints.Loans.V1.GetCheckout;

/// <summary>
/// Exposes the checkout query.
/// </summary>
internal sealed class GetCheckoutEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/checkouts/{checkoutId}", GetCheckoutHandler.Handle)
            .WithName("GetCheckout")
            .WithSummary("Gets a checkout.")
            .WithDescription("Indicates whether the loan was approved, was denied, or depends on the PIN.")
            .Produces<CheckoutResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
