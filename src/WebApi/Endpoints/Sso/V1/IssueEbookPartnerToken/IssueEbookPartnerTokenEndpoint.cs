using Infrastructure.Services;
using Microsoft.FeatureManagement.AspNetCore;

namespace WebApi.Endpoints.Sso.V1.IssueEbookPartnerToken;

/// <summary>
/// Exposes the issuance of the SSO token for the e-book partner platform.
/// </summary>
internal sealed class IssueEbookPartnerTokenEndpoint : IEndpointDefinition
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/ebook-partner/token", IssueEbookPartnerTokenHandler.Handle)
            .WithName("IssueEbookPartnerToken")
            .WithSummary("Issues an SSO token for the e-book partner platform.")
            .WithDescription("The token identifies the member by a pseudonym, without exposing the internal identifier.")
            .Produces<IssueEbookPartnerTokenResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithFeatureGate(FeatureFlags.EbookPartnerSso);

        return app;
    }
}
