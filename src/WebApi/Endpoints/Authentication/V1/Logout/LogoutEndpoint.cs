namespace WebApi.Endpoints.Authentication.V1.Logout;

/// <summary>
/// Exposes the member logout.
/// </summary>
internal sealed class LogoutEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/logout", LogoutHandler.Handle)
            .WithName("Logout")
            .WithSummary("Logs a member out.")
            .WithDescription(
                "Revokes the session, which can no longer be renewed. Access tokens already issued remain valid "
                + "until they expire. The response is the same when the refresh token is unknown.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem();

        return app;
    }
}
