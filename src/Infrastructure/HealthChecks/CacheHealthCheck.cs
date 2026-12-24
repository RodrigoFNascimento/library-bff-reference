using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.HealthChecks;

/// <summary>
/// Checks whether the cache writes and reads values.
/// </summary>
internal sealed class CacheHealthCheck : IHealthCheck
{
    private readonly IDistributedCache _cache;

    public CacheHealthCheck(IDistributedCache cache) => _cache = cache;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        const string Key = "health-check";
        const string ExpectedValue = "ok";

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(5)
        };

        await _cache.SetStringAsync(Key, ExpectedValue, options, cancellationToken);
        var value = await _cache.GetStringAsync(Key, cancellationToken);

        return value == ExpectedValue
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("The value written to the cache could not be read.");
    }
}
