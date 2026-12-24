using Application.Reasons;
using Application.Repositories;
using Domain.Members;
using FluentResults;

namespace Application.Services.LibraryCards;

internal sealed class LibraryCardService : ILibraryCardService
{
    private readonly IMemberRepository _memberRepository;
    private readonly TimeProvider _timeProvider;

    public LibraryCardService(IMemberRepository memberRepository, TimeProvider timeProvider)
    {
        _memberRepository = memberRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<LibraryCard>> GetPrimaryCardAsync(
        string memberId,
        CancellationToken cancellationToken)
    {
        var getLibraryCardsResult = await _memberRepository.GetLibraryCardsAsync(memberId, cancellationToken);

        if (getLibraryCardsResult.IsFailed)
            return getLibraryCardsResult.ToResult();

        var today = _timeProvider.GetToday();
        var primaryCard = getLibraryCardsResult.Value
            .FirstOrDefault(card => card.IsEligibleToBePrimary(today));

        return primaryCard is null
            ? new ContentNotFoundError("No active library card was found.")
            : primaryCard;
    }
}
