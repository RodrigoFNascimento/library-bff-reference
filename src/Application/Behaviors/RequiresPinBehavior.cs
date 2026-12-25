using Application.Messaging;
using Application.RequestPolicies;
using Application.Services.PinValidation;
using FluentResults;

namespace Application.Behaviors;

/// <summary>
/// Validates the PIN of the primary card before running the use case.
/// </summary>
/// <typeparam name="TRequest">Request type.</typeparam>
/// <typeparam name="TResponse">Response type.</typeparam>
internal sealed class RequiresPinBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : RequiresPin, IRequest<TResponse>
    where TResponse : ResultBase, new()
{
    private readonly IPinValidationService _pinValidationService;

    public RequiresPinBehavior(IPinValidationService pinValidationService) =>
        _pinValidationService = pinValidationService;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validateResult = await _pinValidationService.ValidateAsync(
            request.MemberId,
            request.Pin,
            cancellationToken);

        if (validateResult.IsSuccess)
            return await next(cancellationToken);

        var response = new TResponse();
        response.Reasons.AddRange(validateResult.Errors);
        return response;
    }
}
