using Application.Reasons;
using Application.Repositories;
using FluentResults;
using MediatR;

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
        var getLoanLimitResult = await _circulationRepository.GetLoanLimitAsync(
            request.MemberId,
            cancellationToken);

        if (getLoanLimitResult.IsFailed)
            return getLoanLimitResult.ToResult();

        if (getLoanLimitResult.Value.Available == 0)
            return new BusinessError("You have reached the limit of simultaneous loans.");

        var createCheckoutResult = await _circulationRepository.CreateCheckoutAsync(
            request.MemberId,
            request.BookId,
            cancellationToken);

        return createCheckoutResult.Map(checkout =>
            new CreateCheckoutResponse(checkout.CheckoutId, checkout.Status));
    }
}
