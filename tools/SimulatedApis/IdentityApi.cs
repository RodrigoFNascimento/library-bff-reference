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

        group.MapPost("/members/authentication", (LoginRequest request, LibraryData data) =>
        {
            var member = data.Members.FirstOrDefault(member =>
                member.Username == request.Username && member.Password == request.Password);

            return member is null
                ? Results.Problem("Credentials do not match.", statusCode: StatusCodes.Status422UnprocessableEntity)
                : Results.Ok(new { memberId = member.Id, name = member.Name });
        });
    }

    /// <summary>
    /// Contains a member's credentials.
    /// </summary>
    public sealed record LoginRequest(string Username, string Password, string Platform);
}
