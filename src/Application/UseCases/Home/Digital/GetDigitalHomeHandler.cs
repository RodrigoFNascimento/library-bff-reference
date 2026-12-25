using Application.Messaging;
using Application.Repositories;
using Application.Services;
using Application.Services.LibraryCards;
using FluentResults;

namespace Application.UseCases.Home.Digital;

internal sealed class GetDigitalHomeHandler
    : IRequestHandler<GetDigitalHomeRequest, Result<GetDigitalHomeResponse>>
{
    private readonly IDigitalLibraryRepository _digitalLibraryRepository;
    private readonly ILibraryCardService _libraryCardService;
    private readonly TimeProvider _timeProvider;

    public GetDigitalHomeHandler(
        IDigitalLibraryRepository digitalLibraryRepository,
        ILibraryCardService libraryCardService,
        TimeProvider timeProvider)
    {
        _digitalLibraryRepository = digitalLibraryRepository;
        _libraryCardService = libraryCardService;
        _timeProvider = timeProvider;
    }

    public async Task<Result<GetDigitalHomeResponse>> Handle(
        GetDigitalHomeRequest request,
        CancellationToken cancellationToken)
    {
        var getPrimaryCardResult = await _libraryCardService.GetPrimaryCardAsync(
            request.MemberId,
            cancellationToken);

        if (getPrimaryCardResult.IsFailed)
            return getPrimaryCardResult.ToResult();

        var getLoansTask = _digitalLibraryRepository.GetLoansAsync(request.MemberId, cancellationToken);
        var getLoanLimitTask = _digitalLibraryRepository.GetLoanLimitAsync(request.MemberId, cancellationToken);

        await Task.WhenAll(getLoansTask, getLoanLimitTask);

        var getLoansResult = await getLoansTask;
        var getLoanLimitResult = await getLoanLimitTask;

        var requiredResult = Result.Merge(getLoansResult.ToResult(), getLoanLimitResult.ToResult());

        if (requiredResult.IsFailed)
            return requiredResult;

        var today = _timeProvider.GetToday();
        var primaryCard = getPrimaryCardResult.Value;

        return new GetDigitalHomeResponse(
            primaryCard.HolderName,
            primaryCard.Number,
            getLoanLimitResult.Value,
            [.. getLoansResult.Value.Where(loan => loan.IsActive(today)).OrderBy(loan => loan.ExpiresOn)]);
    }
}
