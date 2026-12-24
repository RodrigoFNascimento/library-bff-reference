namespace SimulatedApis;

/// <summary>
/// Simulates the identity API.
/// </summary>
public static class IdentityApi
{
    /// <summary>
    /// Adds the API endpoints.
    /// </summary>
    /// <param name="app">Route builder.</param>
    public static void MapIdentityApi(this IEndpointRouteBuilder app)
    {
        var publicGroup = app.MapGroup("/identity");
        publicGroup.MapGet("/health", () => Results.Ok());
        publicGroup.MapPost("/oauth/token", async (HttpRequest request, TokenStore tokens) =>
        {
            var form = await request.ReadFormAsync();

            return form["client_id"] == LibraryData.ClientId && form["client_secret"] == LibraryData.ClientSecret
                ? Results.Ok(new { access_token = tokens.Issue(), expires_in = 3600 })
                : Results.Unauthorized();
        });

        var group = app.MapGroup("/identity").RequireToken();

        group.MapPost("/members/authentication", (LoginRequest request, LibraryData data, SessionStore sessions) =>
        {
            var member = data.Members.FirstOrDefault(member =>
                member.Username == request.Username && member.Password == request.Password);

            return member is null
                ? Results.Problem("Credentials do not match.", statusCode: StatusCodes.Status422UnprocessableEntity)
                : CreateSessionResponse(sessions.Start(member.Id), member);
        });

        group.MapPost("/members/sessions/refresh", (SessionRequest request, LibraryData data, SessionStore sessions) =>
        {
            var session = sessions.Refresh(request.RefreshToken);

            return session is null
                ? Results.Problem("Refresh token not accepted.", statusCode: StatusCodes.Status422UnprocessableEntity)
                : CreateSessionResponse(session, data.Members.Single(member => member.Id == session.MemberId));
        });

        group.MapPost("/members/sessions/revocation", (SessionRequest request, SessionStore sessions) =>
        {
            sessions.Revoke(request.RefreshToken);
            return Results.NoContent();
        });
    }

    private static IResult CreateSessionResponse(SimulatedSession session, SimulatedMember member) =>
        Results.Ok(new
        {
            sessionId = session.Id,
            memberId = member.Id,
            name = member.Name,
            refreshToken = session.RefreshToken
        });

    /// <summary>
    /// Contains a member's credentials.
    /// </summary>
    public sealed record LoginRequest(string Username, string Password, string Platform);

    /// <summary>
    /// Contains the refresh token that identifies a session.
    /// </summary>
    public sealed record SessionRequest(string RefreshToken);
}
