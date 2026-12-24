using Application.Repositories;
using Domain.Fines;
using FluentResults;
using Infrastructure.ExternalApis;

namespace Infrastructure.Repositories.Fines;

/// <summary>
/// Queries the fines API.
/// </summary>
internal sealed class FineApiRepository : DownstreamApiRepository, IFineRepository
{
    public FineApiRepository(HttpClient httpClient)
        : base(httpClient, "Fines API")
    {
    }

    public async Task<Result<IReadOnlyList<Fine>>> GetPendingFinesAsync(
        string memberId,
        CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<IReadOnlyList<FineApiResponse>>(
            $"members/{Segment(memberId)}/fines?status=pending",
            cancellationToken);

        return getResult.Map<IReadOnlyList<Fine>>(fines =>
        [
            .. fines.Select(fine => new Fine(fine.FineId, fine.Description, fine.Amount))
        ]);
    }
}
