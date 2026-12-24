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

    public async Task<Result<AuthenticatedMember>> AuthenticateMemberAsync(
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

        var sendResult = await SendAsync<AuthenticateMemberApiResponse>(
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

        return sendResult.Map(response => new AuthenticatedMember(response.MemberId, response.Name));
    }
}
