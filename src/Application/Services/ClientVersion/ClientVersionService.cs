using Application.Constants;
using Application.Models.Client;
using Application.Reasons;
using Application.Repositories;
using FluentResults;

namespace Application.Services.ClientVersion;

internal sealed class ClientVersionService : IClientVersionService
{
    private readonly IAppManagementRepository _appManagementRepository;

    public ClientVersionService(IAppManagementRepository appManagementRepository) =>
        _appManagementRepository = appManagementRepository;

    public async Task<Result> CheckAsync(
        string clientPlatform,
        SemanticVersion? clientVersion,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(clientPlatform))
            return new ValidationError(
                HttpHeaderNames.ClientPlatform,
                $"The '{HttpHeaderNames.ClientPlatform}' header is required.");

        if (clientVersion is null)
            return new ValidationError(
                HttpHeaderNames.ClientVersion,
                $"The '{HttpHeaderNames.ClientVersion}' header must contain a semantic version.");

        var getAppVersionsResult = await _appManagementRepository.GetAppVersionsAsync(cancellationToken);

        if (getAppVersionsResult.IsFailed)
            return getAppVersionsResult.ToResult();

        var configuredVersion = getAppVersionsResult.Value.FirstOrDefault(version =>
            string.Equals(
                version.OsFamily.ToString(),
                clientPlatform,
                StringComparison.OrdinalIgnoreCase));

        if (configuredVersion is null)
            return new BusinessError("This platform is not supported by the app.");

        return clientVersion.CompareTo(configuredVersion.MinimumVersion) >= 0
            ? Result.Ok()
            : new ClientUpgradeRequiredError(configuredVersion.MinimumVersion);
    }
}
