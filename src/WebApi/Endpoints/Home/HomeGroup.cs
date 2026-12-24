using Asp.Versioning;
using WebApi.Endpoints.Home.V1.GetDigitalHome;
using WebApi.Endpoints.Home.V1.GetPhysicalHome;

namespace WebApi.Endpoints.Home;

/// <summary>
/// Groups the home screen endpoints.
/// </summary>
internal static class HomeGroup
{
    /// <summary>
    /// Adds the home screen endpoints.
    /// </summary>
    /// <param name="app">Application route builder.</param>
    /// <returns>The route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapHomeEndpoints(this IEndpointRouteBuilder app)
    {
        var apiVersionSet = app.NewApiVersionSet("Home")
            .HasApiVersion(new ApiVersion(1, 0))
            .Build();

        var group = app.MapGroup("v{version:apiVersion}/home")
            .WithApiVersionSet(apiVersionSet)
            .WithTags("Home")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        var v1Group = group.MapToApiVersion(1, 0);
        new GetPhysicalHomeEndpoint().MapEndpoint(v1Group);
        new GetDigitalHomeEndpoint().MapEndpoint(v1Group);

        return app;
    }
}
