using Application.Messaging;
using Application.UseCases.Sso.IssueEbookPartnerToken;
using FluentResults.HttpMapping.Execution;
using System.Security.Claims;
using WebApi.Extensions;

namespace WebApi.Endpoints.Sso.V1.IssueEbookPartnerToken;

/// <summary>
/// Adapts the SSO token issuance to the HTTP contract.
/// </summary>
internal static class IssueEbookPartnerTokenHandler
{
    /// <summary>
    /// Issues the token and converts the result to HTTP.
    /// </summary>
    /// <param name="user">Authenticated identity.</param>
    /// <param name="httpResponse">HTTP response, which receives the cache headers.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        ClaimsPrincipal user,
        HttpResponse httpResponse,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        // The response contains a token, which intermediaries must not store.
        httpResponse.Headers.CacheControl = "no-store";

        var issueTokenResult = await sender.Send(
            new IssueEbookPartnerTokenRequest(user.GetMemberId()),
            cancellationToken);

        return httpResultMapper.Map(issueTokenResult.Map(response => new IssueEbookPartnerTokenResponse(
            response.AccessToken,
            response.ExpiresInSeconds,
            response.IssuedAt)));
    }
}
