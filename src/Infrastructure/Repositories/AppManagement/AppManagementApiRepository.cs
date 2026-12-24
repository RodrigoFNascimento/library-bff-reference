using Application.Models.Client;
using Application.Repositories;
using FluentResults;
using Infrastructure.ExternalApis;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories.AppManagement;

/// <summary>
/// Queries the app management API and keeps the last known versions in memory.
/// </summary>
/// <remarks>
/// The versions are checked on login, session renewal, and loan operations. Keeping the last known
/// ones prevents an outage of this API from blocking all of them.
/// </remarks>
internal sealed class AppManagementApiRepository : DownstreamApiRepository, IAppManagementRepository
{
    private static readonly TimeSpan _refreshInterval = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan _retryInterval = TimeSpan.FromSeconds(30);

    private readonly IMemoryCache _cache;
    private readonly ILogger<AppManagementApiRepository> _logger;
    private readonly TimeProvider _timeProvider;

    public AppManagementApiRepository(
        HttpClient httpClient,
        IMemoryCache cache,
        ILogger<AppManagementApiRepository> logger,
        TimeProvider timeProvider)
        : base(httpClient, "App management API")
    {
        _cache = cache;
        _logger = logger;
        _timeProvider = timeProvider;
    }

    public async Task<Result<IReadOnlyList<AppVersionInfo>>> GetAppVersionsAsync(
        CancellationToken cancellationToken)
    {
        var known = _cache.Get<KnownVersions>(typeof(KnownVersions));

        if (known is not null && _timeProvider.GetUtcNow() < known.RefreshAt)
            return Result.Ok(known.Versions);

        var fetchVersionsResult = await FetchVersionsAsync(cancellationToken);

        if (fetchVersionsResult.IsSuccess)
        {
            Keep(fetchVersionsResult.Value, _refreshInterval);
            return fetchVersionsResult;
        }

        if (known is null)
            return fetchVersionsResult;

        // The failure is consumed here, so no one else would log it.
        var error = fetchVersionsResult.Errors[0];
        var cause = error.Reasons.Count > 0 ? error.Reasons[0] : null;
        _logger.LogWarning(
            (cause as ExceptionalError)?.Exception,
            "Using the last known app versions: {ErrorMessage} Cause: {ErrorCause}",
            error.Message,
            cause?.Message);

        // Waiting before the next attempt prevents every request from being delayed by the outage.
        Keep(known.Versions, _retryInterval);
        return Result.Ok(known.Versions);
    }

    private async Task<Result<IReadOnlyList<AppVersionInfo>>> FetchVersionsAsync(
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

    // The entry never expires, because old versions are better than none during an outage.
    private void Keep(IReadOnlyList<AppVersionInfo> versions, TimeSpan interval) =>
        _cache.Set(typeof(KnownVersions), new KnownVersions(versions, _timeProvider.GetUtcNow() + interval));

    private sealed record KnownVersions(IReadOnlyList<AppVersionInfo> Versions, DateTimeOffset RefreshAt);
}
