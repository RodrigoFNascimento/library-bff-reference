namespace WebApi.Endpoints.Home.V1.GetDigitalHome;

/// <summary>
/// Exposes the home screen data of the digital collection.
/// </summary>
internal sealed class GetDigitalHomeEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/digital", GetDigitalHomeHandler.Handle)
            .WithName("GetDigitalHome")
            .WithSummary("Gets the home screen data of the digital collection.")
            .WithDescription("Combines card, active loans, and limit.")
            .Produces<GetDigitalHomeResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
