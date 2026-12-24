using FluentResults;
using MediatR;

namespace Application.UseCases.Checkouts.CreateCheckout;

/// <summary>
/// Requests the loan of a physical book.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
/// <param name="BookId">Book identifier.</param>
public sealed record CreateCheckoutRequest(
    string MemberId,
    string BookId)
    : IRequest<Result<CreateCheckoutResponse>>;
