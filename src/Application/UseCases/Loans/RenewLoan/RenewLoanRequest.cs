using Application.Messaging;
using Application.RequestPolicies;
using FluentResults;

namespace Application.UseCases.Loans.RenewLoan;

/// <summary>
/// Requests the renewal of a physical loan.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
/// <param name="LoanId">Loan identifier.</param>
/// <param name="CurrentDueDate">Due date shown to the member before the renewal.</param>
/// <param name="Pin">Primary card PIN.</param>
public sealed record RenewLoanRequest(
    string MemberId,
    string LoanId,
    DateOnly CurrentDueDate,
    string Pin)
    : RequiresPin(MemberId, Pin), IRequest<Result<RenewLoanResponse>>;
