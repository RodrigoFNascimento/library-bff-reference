using Asp.Versioning;
using WebApi.Endpoints.Authentication.V1.Login;
using WebApi.Endpoints.Authentication.V1.Logout;
using WebApi.Endpoints.Authentication.V1.Refresh;
using WebApi.Extensions;

namespace WebApi.Endpoints.Authentication;

/// <summary>
/// Groups the authentication endpoints.
/// </summary>
internal static class AuthenticationGroup
{
    /// <summary>
    /// Adds the authentication endpoints.
    /// </summary>
    /// <param name="app">Application route builder.</param>
    /// <returns>The route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
    {
        var apiVersionSet = app.NewApiVersionSet("Authentication")
            .HasApiVersion(new ApiVersion(1, 0))
            .Build();

        var group = app.MapGroup("v{version:apiVersion}/authentication")
            .WithApiVersionSet(apiVersionSet)
            .WithTags("Authentication")
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .AllowAnonymous()
            .RequireClientVersionValidation();

        var v1Group = group.MapToApiVersion(1, 0);
        new LoginEndpoint().MapEndpoint(v1Group);
        new RefreshEndpoint().MapEndpoint(v1Group);
        new LogoutEndpoint().MapEndpoint(v1Group);

        return app;
    }
}
