using Application.Messaging;
using Application.UseCases.Home.Digital;
using FluentResults.HttpMapping.Execution;
using System.Security.Claims;
using WebApi.Extensions;

namespace WebApi.Endpoints.Home.V1.GetDigitalHome;

/// <summary>
/// Adapts the home screen of the digital collection to the HTTP contract.
/// </summary>
internal static class GetDigitalHomeHandler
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
        var getDigitalHomeResult = await sender.Send(
            new GetDigitalHomeRequest(user.GetMemberId()),
            cancellationToken);

        return httpResultMapper.Map(getDigitalHomeResult.Map(response => new GetDigitalHomeResponse
        {
            HolderName = response.HolderName,
            CardNumber = response.CardNumber,
            Limit = HomeLimitResponse.FromDomain(response.Limit),
            Loans =
            [
                .. response.Loans.Select(loan => new GetDigitalHomeLoanResponse
                {
                    LoanId = loan.LoanId,
                    Title = loan.Title,
                    Author = loan.Author,
                    ExpiresOn = loan.ExpiresOn,
                    Format = loan.Format
                })
            ]
        }));
    }
}
