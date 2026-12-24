using Application.Repositories;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.HealthChecks;

/// <summary>
/// Checks the availability of a downstream API.
/// </summary>
/// <remarks>
/// An unavailable API degrades the application but does not take it out of load balancing,
/// because endpoints that do not depend on it keep working.
/// </remarks>
/// <typeparam name="TRepository">Repository that accesses the API.</typeparam>
internal sealed class ExternalApiHealthCheck<TRepository> : IHealthCheck
    where TRepository : IHealthCheckable
{
    private readonly TRepository _repository;

    public ExternalApiHealthCheck(TRepository repository) => _repository = repository;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var checkHealthResult = await _repository.CheckHealthAsync(cancellationToken);

        return checkHealthResult.IsSuccess
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Degraded(checkHealthResult.Errors[0].Message);
    }
}
