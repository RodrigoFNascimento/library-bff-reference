namespace WebApi.Endpoints.Branches.V1.GetOpeningHours;

/// <summary>
/// Exposes the query of a branch's opening hours.
/// </summary>
internal sealed class GetOpeningHoursEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/{branchId}/opening-hours", GetOpeningHoursHandler.Handle)
            .WithName("GetBranchOpeningHours")
            .WithSummary("Gets the opening hours of a branch.")
            .WithDescription("Returns the opening hours from Sunday to Saturday. Days when the branch is closed have no times.")
            .Produces<IReadOnlyList<OpeningHoursResponse>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
