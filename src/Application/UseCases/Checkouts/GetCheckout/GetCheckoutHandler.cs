using Application.Messaging;
using Application.Repositories;
using FluentResults;

namespace Application.UseCases.Checkouts.GetCheckout;

internal sealed class GetCheckoutHandler
    : IRequestHandler<GetCheckoutRequest, Result<GetCheckoutResponse>>
{
    private readonly ICirculationRepository _circulationRepository;

    public GetCheckoutHandler(ICirculationRepository circulationRepository) =>
        _circulationRepository = circulationRepository;

    public async Task<Result<GetCheckoutResponse>> Handle(
        GetCheckoutRequest request,
        CancellationToken cancellationToken)
    {
        var getCheckoutResult = await _circulationRepository.GetCheckoutAsync(
            request.MemberId,
            request.CheckoutId,
            cancellationToken);

        return getCheckoutResult.Map(checkout =>
            new GetCheckoutResponse(checkout.CheckoutId, checkout.Status));
    }
}
