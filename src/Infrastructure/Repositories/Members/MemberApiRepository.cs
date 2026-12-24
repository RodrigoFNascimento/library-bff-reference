using Application.Repositories;
using Domain.Members;
using FluentResults;
using Infrastructure.ExternalApis;

namespace Infrastructure.Repositories.Members;

/// <summary>
/// Queries the member API.
/// </summary>
internal sealed class MemberApiRepository : DownstreamApiRepository, IMemberRepository
{
    public MemberApiRepository(HttpClient httpClient)
        : base(httpClient, "Member API")
    {
    }

    public async Task<Result<IReadOnlyList<LibraryCard>>> GetLibraryCardsAsync(
        string memberId,
        CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<IReadOnlyList<LibraryCardApiResponse>>(
            $"members/{Segment(memberId)}/cards",
            cancellationToken);

        return getResult.Map<IReadOnlyList<LibraryCard>>(cards =>
        [
            .. cards.Select(card => new LibraryCard(
                card.Number,
                card.HolderName,
                MapStatus(card.Status),
                card.IsDependent,
                card.ExpiresOn))
        ]);
    }

    // An unknown status is treated as blocked so that a card is not cleared by mistake.
    private static LibraryCardStatus MapStatus(string status) => status switch
    {
        "active" => LibraryCardStatus.Active,
        "canceled" => LibraryCardStatus.Canceled,
        _ => LibraryCardStatus.Blocked
    };
}
