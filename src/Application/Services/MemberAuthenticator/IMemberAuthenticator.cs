using Application.Models.Identity;
using FluentResults;

namespace Application.Services.MemberAuthenticator;

/// <summary>
/// Authenticates members from the app credentials.
/// </summary>
public interface IMemberAuthenticator
{
    /// <summary>
    /// Authenticates a member and records the event in telemetry.
    /// </summary>
    /// <param name="username">Username.</param>
    /// <param name="password">Password.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The authenticated member, or a failure.</returns>
    Task<Result<AuthenticatedMember>> AuthenticateAsync(
        string username,
        string password,
        CancellationToken cancellationToken);
}
