using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.HealthChecks;

/// <summary>
/// Checks whether the keys that validate the app attestation are available.
/// </summary>
/// <remarks>
/// Keys already in memory are enough: an outage of the provider is noticed only when they are missing.
/// </remarks>
internal sealed class AppAttestationHealthCheck : IHealthCheck
{
    private readonly BaseConfigurationManager _keyManager;

    public AppAttestationHealthCheck(
        [FromKeyedServices(AppAttestationSettings.SectionName)] BaseConfigurationManager keyManager) =>
        _keyManager = keyManager;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _keyManager.GetBaseConfigurationAsync(cancellationToken);

            return HealthCheckResult.Healthy();
        }
        catch (InvalidOperationException exception)
        {
            return HealthCheckResult.Degraded(
                "The keys of the attestation provider are unavailable.",
                exception);
        }
    }
}
