using Application.Models.Client;
using Application.Models.Identity;
using Application.Reasons.Security;
using Application.Repositories;
using FluentResults;
using Infrastructure.ExternalApis;
using System.Net;
using System.Net.Http.Json;

namespace Infrastructure.Repositories.Identity;

/// <summary>
/// Accesses the identity API.
/// </summary>
internal sealed class IdentityApiRepository : DownstreamApiRepository, IIdentityRepository
{
    public IdentityApiRepository(HttpClient httpClient)
        : base(httpClient, "Identity API")
    {
    }

    public async Task<Result<AuthenticatedSession>> AuthenticateMemberAsync(
        string username,
        string password,
        OperatingSystemFamily osFamily,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "members/authentication")
        {
            Content = JsonContent.Create(new
            {
                username,
                password,
                platform = osFamily.ToString()
            })
        };

        var sendResult = await SendAsync<MemberSessionApiResponse>(
            request,
            cancellationToken,
            static statusCode => statusCode switch
            {
                HttpStatusCode.UnprocessableEntity => new SecurityError(
                    "Invalid username or password.",
                    SecurityFailures.InvalidCredentials),
                HttpStatusCode.Locked => new SecurityError(
                    "Too many invalid attempts. Try again later.",
                    SecurityFailures.AuthenticationTemporarilyBlocked),
                _ => null
            });

        return sendResult.Map(MapSession);
    }

    // Has no idempotency key on purpose: a retry would reuse the token and revoke the session.
    public async Task<Result<AuthenticatedSession>> RefreshSessionAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "members/sessions/refresh")
        {
            Content = JsonContent.Create(new { refreshToken })
        };

        var sendResult = await SendAsync<MemberSessionApiResponse>(
            request,
            cancellationToken,
            static statusCode => statusCode == HttpStatusCode.UnprocessableEntity
                ? new SecurityError(
                    "Your session has ended. Log in again.",
                    SecurityFailures.InvalidRefreshToken)
                : null);

        return sendResult.Map(MapSession);
    }

    public async Task<Result> RevokeSessionAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "members/sessions/revocation")
        {
            Content = JsonContent.Create(new { refreshToken })
        };

        return await SendAsync(request, cancellationToken);
    }

    private static AuthenticatedSession MapSession(MemberSessionApiResponse response) =>
        new(
            response.SessionId,
            new AuthenticatedMember(response.MemberId, response.Name),
            response.RefreshToken);
}
