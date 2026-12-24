using Application.Models.Client;
using Application.Models.Identity;
using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Accesses the identity service.
/// </summary>
public interface IIdentityRepository : IHealthCheckable
{
    /// <summary>
    /// Authenticates a member and starts a session.
    /// </summary>
    /// <param name="username">Username.</param>
    /// <param name="password">Password.</param>
    /// <param name="osFamily">App operating system.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The started session, or a failure.</returns>
    Task<Result<AuthenticatedSession>> AuthenticateMemberAsync(
        string username,
        string password,
        OperatingSystemFamily osFamily,
        CancellationToken cancellationToken);

    /// <summary>
    /// Renews a session and replaces its refresh token.
    /// </summary>
    /// <remarks>
    /// Must not be retried automatically: sending a token that was already used revokes the session.
    /// </remarks>
    /// <param name="refreshToken">Latest refresh token of the session.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The session with the new refresh token, or a failure.</returns>
    Task<Result<AuthenticatedSession>> RefreshSessionAsync(
        string refreshToken,
        CancellationToken cancellationToken);

    /// <summary>
    /// Revokes a session, so that it can no longer be renewed.
    /// </summary>
    /// <param name="refreshToken">Refresh token of the session.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success, even when the token is unknown; otherwise, a failure.</returns>
    Task<Result> RevokeSessionAsync(
        string refreshToken,
        CancellationToken cancellationToken);
}
