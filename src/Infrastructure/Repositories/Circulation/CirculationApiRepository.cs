using Application.Constants;
using Application.Reasons;
using Application.Repositories;
using Domain.Checkouts;
using Domain.Holds;
using Domain.Loans;
using FluentResults;
using Infrastructure.ExternalApis;
using System.Net;
using System.Net.Http.Json;

namespace Infrastructure.Repositories.Circulation;

/// <summary>
/// Accesses the circulation API of the physical collection.
/// </summary>
internal sealed class CirculationApiRepository : DownstreamApiRepository, ICirculationRepository
{
    public CirculationApiRepository(HttpClient httpClient)
        : base(httpClient, "Circulation API")
    {
    }

    public async Task<Result<IReadOnlyList<Loan>>> GetLoansAsync(
        string memberId,
        CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<IReadOnlyList<LoanApiResponse>>(
            $"{GetBaseUri(memberId)}/loans",
            cancellationToken);

        return getResult.Map<IReadOnlyList<Loan>>(loans =>
        [
            .. loans.Select(loan => new Loan(
                loan.LoanId,
                loan.Title,
                loan.Author,
                loan.DueDate,
                loan.RenewalCount,
                loan.IsReservedByAnotherMember))
        ]);
    }

    public async Task<Result<IReadOnlyList<Hold>>> GetHoldsAsync(
        string memberId,
        CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<IReadOnlyList<HoldApiResponse>>(
            $"{GetBaseUri(memberId)}/holds",
            cancellationToken);

        return getResult.Map<IReadOnlyList<Hold>>(holds =>
        [
            .. holds.Select(hold => new Hold(
                hold.HoldId,
                hold.Title,
                hold.QueuePosition,
                hold.PickupDeadline))
        ]);
    }

    public async Task<Result<LoanLimit>> GetLoanLimitAsync(string memberId, CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<LoanLimitApiResponse>($"{GetBaseUri(memberId)}/limit", cancellationToken);

        return getResult.Map(limit => limit.ToDomain());
    }

    public async Task<Result> RenewLoanAsync(
        string memberId,
        string loanId,
        DateOnly newDueDate,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Put,
            $"{GetBaseUri(memberId)}/loans/{Segment(loanId)}/due-date")
        {
            Content = JsonContent.Create(new { dueDate = newDueDate })
        };

        return await SendAsync(request, cancellationToken);
    }

    public async Task<Result<Checkout>> CreateCheckoutAsync(
        string memberId,
        string bookId,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{GetBaseUri(memberId)}/checkouts")
        {
            Content = JsonContent.Create(new { bookId })
        };

        // The key lets both the app and the resilience pipeline retry the POST without duplicating the checkout.
        request.Headers.Add(HttpHeaderNames.IdempotencyKey, idempotencyKey);

        var sendResult = await SendAsync<CheckoutApiResponse>(
            request,
            cancellationToken,
            static statusCode => statusCode switch
            {
                HttpStatusCode.Conflict => new BusinessError("You have reached the limit of simultaneous loans."),
                HttpStatusCode.UnprocessableEntity => new BusinessError(
                    "This request was already used to check out another book."),
                _ => null
            });

        return sendResult.Bind(CheckoutMapper.ToDomain);
    }

    public async Task<Result<Checkout>> GetCheckoutAsync(
        string memberId,
        string checkoutId,
        CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<CheckoutApiResponse>(
            $"{GetBaseUri(memberId)}/checkouts/{Segment(checkoutId)}",
            cancellationToken);

        return getResult.Bind(CheckoutMapper.ToDomain);
    }

    public async Task<Result> ConfirmCheckoutAsync(
        string memberId,
        string checkoutId,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"{GetBaseUri(memberId)}/checkouts/{Segment(checkoutId)}/confirmation");

        return await SendAsync(request, cancellationToken);
    }

    private static string GetBaseUri(string memberId) => $"members/{Segment(memberId)}";
}
