using Application.Messaging;
using Application.UseCases.Branches.GetOpeningHours;
using FluentResults.HttpMapping.Execution;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Endpoints.Branches.V1.GetOpeningHours;

/// <summary>
/// Adapts the opening hours query to the HTTP contract.
/// </summary>
internal static class GetOpeningHoursHandler
{
    /// <summary>
    /// Queries the opening hours and converts the result to HTTP.
    /// </summary>
    /// <param name="branchId">Branch identifier.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        [FromRoute(Name = "branchId")] string branchId,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        var getOpeningHoursResult = await sender.Send(new GetOpeningHoursRequest(branchId), cancellationToken);

        return httpResultMapper.Map(getOpeningHoursResult.Map<IReadOnlyList<OpeningHoursResponse>>(response =>
        [
            .. response.Days.Select(day => new OpeningHoursResponse
            {
                DayOfWeek = (int)day.DayOfWeek,
                IsClosed = day.IsClosed,
                OpensAt = day.OpensAt,
                ClosesAt = day.ClosesAt
            })
        ]));
    }
}
