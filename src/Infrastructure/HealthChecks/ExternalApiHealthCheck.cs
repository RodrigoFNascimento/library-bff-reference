using Application.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.HealthChecks;

/// <summary>
/// Checks the availability of a downstream API.
/// </summary>
/// <remarks>
/// An unavailable API degrades the application but does not take it out of load balancing,
/// because endpoints that do not depend on it keep working. The result is reused for a few seconds,
/// so that frequent calls to the public health route do not reach the API.
/// </remarks>
/// <typeparam name="TRepository">Repository that accesses the API.</typeparam>
internal sealed class ExternalApiHealthCheck<TRepository> : IHealthCheck
    where TRepository : IHealthCheckable
{
    private static readonly TimeSpan _cacheDuration = TimeSpan.FromSeconds(5);

    private readonly IMemoryCache _cache;
    private readonly TRepository _repository;

    public ExternalApiHealthCheck(IMemoryCache cache, TRepository repository)
    {
        _cache = cache;
        _repository = repository;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // The task is stored, not its result, so that simultaneous calls share the same check. For the same
        // reason, a caller that gives up does not cancel it: the resilience pipeline limits its duration.
        var checkHealthTask = _cache.GetOrCreate(
            typeof(ExternalApiHealthCheck<TRepository>),
            entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _cacheDuration;

                return _repository.CheckHealthAsync(CancellationToken.None);
            })!;

        var checkHealthResult = await checkHealthTask.WaitAsync(cancellationToken);

        return checkHealthResult.IsSuccess
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Degraded(checkHealthResult.Errors[0].Message);
    }
}
