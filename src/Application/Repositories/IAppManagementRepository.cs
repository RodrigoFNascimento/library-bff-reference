using Application.Models.Client;
using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Queries the app release settings.
/// </summary>
public interface IAppManagementRepository : IHealthCheckable
{
    /// <summary>
    /// Gets the minimum app versions by operating system.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The configured versions, or a failure.</returns>
    Task<Result<IReadOnlyList<AppVersionInfo>>> GetAppVersionsAsync(CancellationToken cancellationToken);
}
