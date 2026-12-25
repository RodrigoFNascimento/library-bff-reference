using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace WebApi.Endpoints;

/// <summary>
/// Maps the operational endpoints.
/// </summary>
internal static class HealthEndpoints
{
    /// <summary>
    /// Adds the readiness and liveness checks.
    /// </summary>
    /// <param name="app">Application route builder.</param>
    /// <returns>The route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = static check => check.Tags.Contains("ready")
        }).AllowAnonymous();

        app.MapHealthChecks("/alive", new HealthCheckOptions
        {
            Predicate = static check => check.Tags.Contains("live")
        }).AllowAnonymous();

        return app;
    }
}
