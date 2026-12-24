using System.Collections.Concurrent;

namespace SimulatedApis;

/// <summary>
/// Hosts, in a single process, the internal APIs consumed by the BFF.
/// </summary>
/// <remarks>
/// The data is fictional, kept in memory, and reset on every run.
/// </remarks>
public static class SimulatorApp
{
    /// <summary>
    /// Creates the application with all the simulated APIs.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>The application, ready to start.</returns>
    public static WebApplication Create(params string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services
            .AddProblemDetails()
            .AddSingleton<AppAttestationIssuer>()
            .AddSingleton<FailureSimulator>()
            .AddSingleton<LibraryData>()
            .AddSingleton<PinAttempts>()
            .AddSingleton<SessionStore>()
            .AddSingleton<TokenStore>();

        var app = builder.Build();
        app.UseStatusCodePages();
        app.Use(FailureSimulator.InterceptAsync);

        app.MapFailureEndpoints();
        app.MapIdentityApi();
        app.MapAppAttestationApi();

        MapApi(app, "members").MapMemberApi();
        MapApi(app, "circulation").MapCirculationApi();
        MapApi(app, "digital-library").MapDigitalLibraryApi();
        MapApi(app, "fines").MapFineApi();
        MapApi(app, "branches").MapBranchApi();
        MapApi(app, "app-management").MapAppManagementApi();
        MapApi(app, "pin").MapPinApi();

        return app;
    }

    private static RouteGroupBuilder MapApi(WebApplication app, string name)
    {
        app.MapGet($"/{name}/health", () => Results.Ok());

        return app.MapGroup($"/{name}").RequireToken();
    }
}

/// <summary>
/// Stores the opaque tokens issued to the application.
/// </summary>
public sealed class TokenStore
{
    private readonly ConcurrentDictionary<string, byte> _tokens = new();

    /// <summary>
    /// Issues a token.
    /// </summary>
    /// <returns>The issued token.</returns>
    public string Issue()
    {
        var token = Guid.NewGuid().ToString("N");
        _tokens[token] = 0;
        return token;
    }

    /// <summary>
    /// Checks whether a token was issued and not revoked.
    /// </summary>
    /// <param name="authorization">Authorization header value.</param>
    /// <returns><see langword="true"/> if the token is valid; otherwise, <see langword="false"/>.</returns>
    public bool IsValid(string authorization) =>
        authorization.StartsWith("Bearer ", StringComparison.Ordinal)
        && _tokens.ContainsKey(authorization["Bearer ".Length..]);

    /// <summary>
    /// Revokes all tokens, to demonstrate automatic renewal in the BFF.
    /// </summary>
    public void RevokeAll() => _tokens.Clear();
}

/// <summary>
/// Requires the application token in the simulated APIs.
/// </summary>
public static class TokenExtensions
{
    /// <summary>
    /// Responds with <c>401</c> when the token is missing or invalid.
    /// </summary>
    /// <param name="group">Endpoint group.</param>
    /// <returns>The group, for chaining.</returns>
    public static RouteGroupBuilder RequireToken(this RouteGroupBuilder group)
    {
        group.AddEndpointFilter(async (context, next) =>
        {
            var tokens = context.HttpContext.RequestServices.GetRequiredService<TokenStore>();

            return tokens.IsValid(context.HttpContext.Request.Headers.Authorization.ToString())
                ? await next(context)
                : Results.Unauthorized();
        });

        return group;
    }
}
