namespace WebApi.Endpoints.Home.V1.GetPhysicalHome;

/// <summary>
/// Exposes the home screen data of the physical collection.
/// </summary>
internal sealed class GetPhysicalHomeEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/physical", GetPhysicalHomeHandler.Handle)
            .WithName("GetPhysicalHome")
            .WithSummary("Gets the home screen data of the physical collection.")
            .WithDescription("Combines card, loans, limit, fines, and holds.")
            .Produces<GetPhysicalHomeResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
