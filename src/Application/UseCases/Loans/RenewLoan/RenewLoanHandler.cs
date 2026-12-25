using Application.Messaging;
using Application.Reasons;
using Application.Repositories;
using Application.Services;
using Domain.Loans;
using FluentResults;

namespace Application.UseCases.Loans.RenewLoan;

internal sealed class RenewLoanHandler : IRequestHandler<RenewLoanRequest, Result<RenewLoanResponse>>
{
    private readonly ICirculationRepository _circulationRepository;
    private readonly TimeProvider _timeProvider;

    public RenewLoanHandler(ICirculationRepository circulationRepository, TimeProvider timeProvider)
    {
        _circulationRepository = circulationRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<RenewLoanResponse>> Handle(
        RenewLoanRequest request,
        CancellationToken cancellationToken)
    {
        var getLoansResult = await _circulationRepository.GetLoansAsync(request.MemberId, cancellationToken);

        if (getLoansResult.IsFailed)
            return getLoansResult.ToResult();

        var loan = getLoansResult.Value.FirstOrDefault(loan => loan.LoanId == request.LoanId);

        if (loan is null)
            return new ContentNotFoundError("The loan was not found.");

        // The app repeats the request when it does not receive the response of a renewal that succeeded.
        if (loan.WasRenewedFrom(request.CurrentDueDate))
            return new RenewLoanResponse(loan.DueDate, loan.RemainingRenewals);

        if (loan.DueDate != request.CurrentDueDate)
            return new BusinessError("The due date of this loan has changed. Check it before renewing.");

        var refusal = loan.GetRenewalRefusal(_timeProvider.GetToday());

        if (refusal is not null)
            return new BusinessError(DescribeRefusal(refusal.Value));

        var newDueDate = loan.GetRenewedDueDate();

        var renewLoanResult = await _circulationRepository.RenewLoanAsync(
            request.MemberId,
            request.LoanId,
            newDueDate,
            cancellationToken);

        if (renewLoanResult.IsFailed)
            return renewLoanResult;

        return new RenewLoanResponse(
            newDueDate,
            loan.RemainingRenewals - 1);
    }

    private static string DescribeRefusal(RenewalRefusal refusal) => refusal switch
    {
        RenewalRefusal.Overdue => "The loan is overdue. Return the book at a branch.",
        RenewalRefusal.LimitReached => "The loan has reached the renewal limit.",
        RenewalRefusal.ReservedByAnotherMember => "The book is on hold for another member.",
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, "Unknown refusal reason.")
    };
}
