using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Defines an external dependency whose availability can be checked.
/// </summary>
public interface IHealthCheckable
{
    /// <summary>
    /// Checks whether the dependency is available.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success when the dependency responds correctly; otherwise, a failure.</returns>
    Task<Result> CheckHealthAsync(CancellationToken cancellationToken);
}
