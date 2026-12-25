using Application.Messaging;
using Application.Repositories;
using FluentResults;

namespace Application.UseCases.Checkouts.CreateCheckout;

internal sealed class CreateCheckoutHandler
    : IRequestHandler<CreateCheckoutRequest, Result<CreateCheckoutResponse>>
{
    private readonly ICirculationRepository _circulationRepository;

    public CreateCheckoutHandler(ICirculationRepository circulationRepository) =>
        _circulationRepository = circulationRepository;

    public async Task<Result<CreateCheckoutResponse>> Handle(
        CreateCheckoutRequest request,
        CancellationToken cancellationToken)
    {
        // The limit is checked by the circulation API, which knows whether the key was already used. Checking it
        // here would refuse the retry of the checkout that used the last available loan.
        var createCheckoutResult = await _circulationRepository.CreateCheckoutAsync(
            request.MemberId,
            request.BookId,
            request.IdempotencyKey,
            cancellationToken);

        return createCheckoutResult.Map(checkout =>
            new CreateCheckoutResponse(checkout.CheckoutId, checkout.Status));
    }
}
