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
    /// Authenticates a member.
    /// </summary>
    /// <param name="username">Username.</param>
    /// <param name="password">Password.</param>
    /// <param name="osFamily">App operating system.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The authenticated member, or a failure.</returns>
    Task<Result<AuthenticatedMember>> AuthenticateMemberAsync(
        string username,
        string password,
        OperatingSystemFamily osFamily,
        CancellationToken cancellationToken);
}
