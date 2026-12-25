using Application.Messaging;
using Application.UseCases.Home.Physical;
using FluentResults.HttpMapping.Execution;
using System.Security.Claims;
using WebApi.Extensions;

namespace WebApi.Endpoints.Home.V1.GetPhysicalHome;

/// <summary>
/// Adapts the home screen of the physical collection to the HTTP contract.
/// </summary>
internal static class GetPhysicalHomeHandler
{
    /// <summary>
    /// Queries the home screen data and converts the result to HTTP.
    /// </summary>
    /// <param name="user">Authenticated identity.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        ClaimsPrincipal user,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        var getPhysicalHomeResult = await sender.Send(
            new GetPhysicalHomeRequest(user.GetMemberId()),
            cancellationToken);

        return httpResultMapper.Map(getPhysicalHomeResult.Map(response => new GetPhysicalHomeResponse
        {
            HolderName = response.HolderName,
            CardNumber = response.CardNumber,
            Limit = HomeLimitResponse.FromDomain(response.Limit),
            Loans =
            [
                .. response.Loans.Select(loan => new GetPhysicalHomeLoanResponse
                {
                    LoanId = loan.LoanId,
                    Title = loan.Title,
                    Author = loan.Author,
                    DueDate = loan.DueDate,
                    IsOverdue = loan.IsOverdue,
                    CanBeRenewed = loan.CanBeRenewed,
                    EstimatedFine = loan.EstimatedFine
                })
            ],
            PendingFinesAmount = response.PendingFinesAmount,
            Holds = response.Holds is null
                ? null
                :
                [
                    .. response.Holds.Select(hold => new GetPhysicalHomeHoldResponse
                    {
                        HoldId = hold.HoldId,
                        Title = hold.Title,
                        IsReadyForPickup = hold.IsReadyForPickup,
                        QueuePosition = hold.QueuePosition,
                        PickupDeadline = hold.PickupDeadline
                    })
                ],
            UnavailableSections = response.Holds is null ? ["holds"] : []
        }));
    }
}
