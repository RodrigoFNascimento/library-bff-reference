using WebApi.Endpoints.Discovery.GetJwks;

namespace WebApi.Endpoints.Discovery;

/// <summary>
/// Groups the discovery endpoints, which are public and not versioned.
/// </summary>
internal static class DiscoveryGroup
{
    /// <summary>
    /// Adds the discovery endpoints.
    /// </summary>
    /// <param name="app">Application route builder.</param>
    /// <returns>The route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapDiscoveryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(".well-known")
            .WithTags("Discovery")
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .AllowAnonymous();

        new GetJwksEndpoint().MapEndpoint(group);

        return app;
    }
}
