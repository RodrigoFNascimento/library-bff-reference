using Asp.Versioning;
using WebApi.Endpoints.Sso.V1.IssueEbookPartnerToken;

namespace WebApi.Endpoints.Sso;

/// <summary>
/// Groups the Single Sign-On (SSO) endpoints.
/// </summary>
internal static class SsoGroup
{
    /// <summary>
    /// Adds the SSO endpoints.
    /// </summary>
    /// <param name="app">Application route builder.</param>
    /// <returns>The route builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapSsoEndpoints(this IEndpointRouteBuilder app)
    {
        var apiVersionSet = app.NewApiVersionSet("SSO")
            .HasApiVersion(new ApiVersion(1, 0))
            .Build();

        var group = app.MapGroup("v{version:apiVersion}/sso")
            .WithApiVersionSet(apiVersionSet)
            .WithTags("SSO")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireAuthorization();

        var v1Group = group.MapToApiVersion(1, 0);
        new IssueEbookPartnerTokenEndpoint().MapEndpoint(v1Group);

        return app;
    }
}
