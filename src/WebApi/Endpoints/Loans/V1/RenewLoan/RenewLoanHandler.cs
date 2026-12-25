using Application.Messaging;
using FluentResults.HttpMapping.Execution;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApi.Extensions;

namespace WebApi.Endpoints.Loans.V1.RenewLoan;

/// <summary>
/// Adapts the renewal to the HTTP contract.
/// </summary>
internal static class RenewLoanHandler
{
    /// <summary>
    /// Renews the loan and converts the result to HTTP.
    /// </summary>
    /// <param name="loanId">Loan identifier.</param>
    /// <param name="request">Member PIN.</param>
    /// <param name="user">Authenticated identity.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        [FromRoute(Name = "loanId")] string loanId,
        RenewLoanRequest request,
        ClaimsPrincipal user,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        var applicationRequest = new Application.UseCases.Loans.RenewLoan.RenewLoanRequest(
            user.GetMemberId(),
            loanId,
            request.CurrentDueDate!.Value,
            request.Pin);

        var renewLoanResult = await sender.Send(applicationRequest, cancellationToken);

        return httpResultMapper.Map(renewLoanResult.Map(response =>
            new RenewLoanResponse(response.DueDate, response.RemainingRenewals)));
    }
}
