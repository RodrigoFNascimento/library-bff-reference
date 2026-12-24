using WebApi.Extensions;

namespace WebApi.Endpoints.Authentication.V1.Refresh;

/// <summary>
/// Exposes the renewal of the member session.
/// </summary>
internal sealed class RefreshEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/refresh", RefreshHandler.Handle)
            .WithName("Refresh")
            .WithSummary("Renews the session.")
            .WithDescription(
                "Exchanges the refresh token for new tokens. Each refresh token can be used only once: "
                + "sending it again revokes the session.")
            .Produces<RefreshResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .RequireAppAttestation();

        return app;
    }
}
