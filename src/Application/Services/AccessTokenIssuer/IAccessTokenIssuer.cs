using Application.Models.Identity;
using FluentResults;

namespace Application.Services.AccessTokenIssuer;

/// <summary>
/// Issues the API access tokens.
/// </summary>
public interface IAccessTokenIssuer
{
    /// <summary>
    /// Issues an access token for a member session.
    /// </summary>
    /// <param name="member">Authenticated member.</param>
    /// <param name="sessionId">Session identifier.</param>
    /// <returns>The issued token, or a failure when the signing certificate cannot be used.</returns>
    Result<IssuedToken> Issue(AuthenticatedMember member, string sessionId);
}
