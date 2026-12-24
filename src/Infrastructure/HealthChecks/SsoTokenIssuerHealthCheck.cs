using Application.Services.SsoTokenIssuer;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.HealthChecks;

/// <summary>
/// Checks whether the SSO signing certificate can be used.
/// </summary>
internal sealed class SsoTokenIssuerHealthCheck : IHealthCheck
{
    private readonly ISsoTokenIssuer _ssoTokenIssuer;

    public SsoTokenIssuerHealthCheck(ISsoTokenIssuer ssoTokenIssuer) => _ssoTokenIssuer = ssoTokenIssuer;

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var checkHealthResult = _ssoTokenIssuer.CheckHealth();

        return Task.FromResult(checkHealthResult.IsSuccess
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Degraded(checkHealthResult.Errors[0].Message));
    }
}
