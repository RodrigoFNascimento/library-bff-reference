using Application.Reasons;
using Application.Reasons.Security;
using Application.Services.SpanEnricher;
using FluentResults;
using MediatR;

namespace Application.Behaviors;

/// <summary>
/// Sets the span status according to the use case result.
/// </summary>
/// <typeparam name="TRequest">Request type.</typeparam>
/// <typeparam name="TResponse">Response type.</typeparam>
internal sealed class EnrichesSpanBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : ResultBase
{
    private readonly ISpanEnricher _spanEnricher;

    public EnrichesSpanBehavior(ISpanEnricher spanEnricher) => _spanEnricher = spanEnricher;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next(cancellationToken);

        if (response.IsSuccess)
            return response;

        // Expected failures from internal checks are not application errors.
        if (response.Errors.Any(error => error.IsExpected()))
            _spanEnricher.SetSuccessStatus();
        else
            _spanEnricher.SetErrorStatus(response.Errors[0].Message);

        return response;
    }
}
