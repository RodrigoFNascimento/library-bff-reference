using Asp.Versioning;
using WebApi.Endpoints.Branches.V1.GetOpeningHours;

namespace WebApi.Endpoints.Branches;

/// <summary>
/// Groups the library branch endpoints.
/// </summary>
internal static class BranchGroup
{
    /// <summary>
    /// Adds the branch endpoints.
    /// </summary>
    /// <param name="app">Application route builder.</param>
    /// <returns>The route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapBranchEndpoints(this IEndpointRouteBuilder app)
    {
        var apiVersionSet = app.NewApiVersionSet("Branches")
            .HasApiVersion(new ApiVersion(1, 0))
            .Build();

        var group = app.MapGroup("v{version:apiVersion}/branches")
            .WithApiVersionSet(apiVersionSet)
            .WithTags("Branches")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        var v1Group = group.MapToApiVersion(1, 0);
        new GetOpeningHoursEndpoint().MapEndpoint(v1Group);

        return app;
    }
}
