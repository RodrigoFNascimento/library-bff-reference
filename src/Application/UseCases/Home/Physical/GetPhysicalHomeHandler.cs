using Application.Messaging;
using Application.Repositories;
using Application.Services;
using Application.Services.LibraryCards;
using Domain.Loans;
using FluentResults;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Home.Physical;

/// <summary>
/// Aggregates member data, loans, limit, fines, and holds into a single response.
/// </summary>
/// <remarks>
/// Holds are optional: their unavailability does not prevent the screen from being shown.
/// The other queries are required.
/// </remarks>
internal sealed class GetPhysicalHomeHandler
    : IRequestHandler<GetPhysicalHomeRequest, Result<GetPhysicalHomeResponse>>
{
    private readonly ICirculationRepository _circulationRepository;
    private readonly IFineRepository _fineRepository;
    private readonly ILibraryCardService _libraryCardService;
    private readonly ILogger<GetPhysicalHomeHandler> _logger;
    private readonly TimeProvider _timeProvider;

    public GetPhysicalHomeHandler(
        ICirculationRepository circulationRepository,
        IFineRepository fineRepository,
        ILibraryCardService libraryCardService,
        ILogger<GetPhysicalHomeHandler> logger,
        TimeProvider timeProvider)
    {
        _circulationRepository = circulationRepository;
        _fineRepository = fineRepository;
        _libraryCardService = libraryCardService;
        _logger = logger;
        _timeProvider = timeProvider;
    }

    public async Task<Result<GetPhysicalHomeResponse>> Handle(
        GetPhysicalHomeRequest request,
        CancellationToken cancellationToken)
    {
        var getPrimaryCardResult = await _libraryCardService.GetPrimaryCardAsync(
            request.MemberId,
            cancellationToken);

        if (getPrimaryCardResult.IsFailed)
            return getPrimaryCardResult.ToResult();

        var getLoansTask = _circulationRepository.GetLoansAsync(request.MemberId, cancellationToken);
        var getLoanLimitTask = _circulationRepository.GetLoanLimitAsync(request.MemberId, cancellationToken);
        var getPendingFinesTask = _fineRepository.GetPendingFinesAsync(request.MemberId, cancellationToken);
        var getHoldsTask = _circulationRepository.GetHoldsAsync(request.MemberId, cancellationToken);

        await Task.WhenAll(getLoansTask, getLoanLimitTask, getPendingFinesTask, getHoldsTask);

        var getLoansResult = await getLoansTask;
        var getLoanLimitResult = await getLoanLimitTask;
        var getPendingFinesResult = await getPendingFinesTask;
        var getHoldsResult = await getHoldsTask;

        var requiredResult = Result.Merge(
            getLoansResult.ToResult(),
            getLoanLimitResult.ToResult(),
            getPendingFinesResult.ToResult());

        if (requiredResult.IsFailed)
            return requiredResult;

        // The failure is consumed here, so LoggingBehavior would not log it.
        if (getHoldsResult.IsFailed)
            _logger.LogWarning(
                "Home screen shown without holds: {ErrorMessage}",
                getHoldsResult.Errors[0].Message);

        var today = _timeProvider.GetToday();
        var primaryCard = getPrimaryCardResult.Value;

        return new GetPhysicalHomeResponse(
            primaryCard.HolderName,
            primaryCard.Number,
            getLoanLimitResult.Value,
            [.. getLoansResult.Value.OrderBy(loan => loan.DueDate).Select(loan => MapLoan(loan, today))],
            getPendingFinesResult.Value.Sum(fine => fine.Amount),
            getHoldsResult.ValueOrDefault);
    }

    private static PhysicalHomeLoan MapLoan(Loan loan, DateOnly today) =>
        new(
            loan.LoanId,
            loan.Title,
            loan.Author,
            loan.DueDate,
            loan.IsOverdue(today),
            CanBeRenewed: loan.GetRenewalRefusal(today) is null,
            loan.CalculateFine(today));
}
