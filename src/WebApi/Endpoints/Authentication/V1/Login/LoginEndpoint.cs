using WebApi.Extensions;

namespace WebApi.Endpoints.Authentication.V1.Login;

/// <summary>
/// Exposes the member login.
/// </summary>
internal sealed class LoginEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/login", LoginHandler.Handle)
            .WithName("Login")
            .WithSummary("Logs a member in.")
            .WithDescription(
                "Validates the member credentials and starts a session, with an access token and a refresh token.")
            .Produces<LoginResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .RequireAppAttestation();

        return app;
    }
}
