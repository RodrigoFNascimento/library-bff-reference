using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.HealthChecks;

/// <summary>
/// Checks whether the certificate that signs the access tokens can be used.
/// </summary>
internal sealed class AccessTokenCertificateHealthCheck : IHealthCheck
{
    private readonly SigningCertificateProvider _certificateProvider;

    public AccessTokenCertificateHealthCheck(
        [FromKeyedServices(JwtSettings.SectionName)] SigningCertificateProvider certificateProvider) =>
        _certificateProvider = certificateProvider;

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var getCertificateResult = _certificateProvider.GetCertificate();

        return Task.FromResult(getCertificateResult.IsSuccess
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Degraded(getCertificateResult.Errors[0].Message));
    }
}
