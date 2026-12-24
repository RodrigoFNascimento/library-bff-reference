using Application.Models.Client;
using Application.Repositories;
using FluentResults;
using Infrastructure.ExternalApis;

namespace Infrastructure.Repositories.AppManagement;

/// <summary>
/// Queries the app management API.
/// </summary>
internal sealed class AppManagementApiRepository : DownstreamApiRepository, IAppManagementRepository
{
    public AppManagementApiRepository(HttpClient httpClient)
        : base(httpClient, "App management API")
    {
    }

    public async Task<Result<IReadOnlyList<AppVersionInfo>>> GetAppVersionsAsync(
        CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<IReadOnlyList<AppVersionApiResponse>>("app-versions", cancellationToken);

        if (getResult.IsFailed)
            return getResult.ToResult();

        List<AppVersionInfo> versions = [];

        foreach (var item in getResult.Value)
        {
            // Platforms this app does not support are ignored.
            if (!Enum.TryParse<OperatingSystemFamily>(item.Platform, ignoreCase: true, out var osFamily))
                continue;

            if (!SemanticVersion.TryParse(item.MinimumVersion, out var minimumVersion))
                return new Error($"The minimum version configured for {osFamily} is invalid.");

            versions.Add(new AppVersionInfo(osFamily, minimumVersion!));
        }

        return versions;
    }
}
