using Application.Messaging;
using Application.Reasons;
using Application.Repositories;
using FluentResults;

namespace Application.UseCases.Checkouts.ConfirmCheckout;

/// <summary>
/// Completes checkouts awaiting the PIN, already validated by <c>RequiresPinBehavior</c>.
/// </summary>
internal sealed class ConfirmCheckoutHandler : IRequestHandler<ConfirmCheckoutRequest, Result>
{
    private readonly ICirculationRepository _circulationRepository;

    public ConfirmCheckoutHandler(ICirculationRepository circulationRepository) =>
        _circulationRepository = circulationRepository;

    public async Task<Result> Handle(
        ConfirmCheckoutRequest request,
        CancellationToken cancellationToken)
    {
        var getCheckoutResult = await _circulationRepository.GetCheckoutAsync(
            request.MemberId,
            request.CheckoutId,
            cancellationToken);

        if (getCheckoutResult.IsFailed)
            return getCheckoutResult.ToResult();

        if (!getCheckoutResult.Value.IsAwaitingPin)
            return new BusinessError("This checkout is not awaiting PIN confirmation.");

        return await _circulationRepository.ConfirmCheckoutAsync(
            request.MemberId,
            request.CheckoutId,
            cancellationToken);
    }
}
