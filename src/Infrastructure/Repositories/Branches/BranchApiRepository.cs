using Application.Repositories;
using Domain.Branches;
using FluentResults;
using Infrastructure.ExternalApis;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Infrastructure.Repositories.Branches;

/// <summary>
/// Queries the branch API, caching the opening hours, which rarely change.
/// </summary>
internal sealed class BranchApiRepository : DownstreamApiRepository, IBranchRepository
{
    private static readonly DistributedCacheEntryOptions _cacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
    };

    private readonly IDistributedCache _cache;

    public BranchApiRepository(HttpClient httpClient, IDistributedCache cache)
        : base(httpClient, "Branch API") =>
        _cache = cache;

    public async Task<Result<IReadOnlyList<OpeningHours>>> GetOpeningHoursAsync(
        string branchId,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"branches:{branchId}:opening-hours";
        var cachedHours = await _cache.GetStringAsync(cacheKey, cancellationToken);

        if (cachedHours is not null)
            return JsonSerializer.Deserialize<List<OpeningHours>>(cachedHours)!;

        var getResult = await GetAsync<IReadOnlyList<OpeningHoursApiResponse>>(
            $"branches/{Segment(branchId)}/opening-hours",
            cancellationToken);

        if (getResult.IsFailed)
            return getResult.ToResult();

        List<OpeningHours> openingHours =
        [
            .. getResult.Value.Select(item =>
                new OpeningHours((DayOfWeek)item.DayOfWeek, item.OpensAt, item.ClosesAt))
        ];

        await _cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(openingHours),
            _cacheOptions,
            cancellationToken);

        return openingHours;
    }
}
