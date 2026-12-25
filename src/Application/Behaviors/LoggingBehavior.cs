using Application.Messaging;
using Application.Reasons;
using FluentResults;
using Microsoft.Extensions.Logging;

namespace Application.Behaviors;

/// <summary>
/// Logs, exactly once, the failures returned by use cases.
/// </summary>
/// <remarks>
/// The request content is included in the log scope. Sensitive properties
/// must be in the Serilog masking list.
/// </remarks>
/// <typeparam name="TRequest">Request type.</typeparam>
/// <typeparam name="TResponse">Response type.</typeparam>
internal sealed class LoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : ResultBase
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger) => _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next(cancellationToken);

        if (response.IsSuccess)
            return response;

        var error = response.Errors[0];
        var cause = error.Reasons.Count > 0 ? error.Reasons[0] : null;
        var level = error.IsExpected() ? LogLevel.Warning : LogLevel.Error;

        if (!_logger.IsEnabled(level))
            return response;

        Dictionary<string, object?> state = new()
        {
            ["@request.content"] = request,
            ["error.metadata"] = error.Metadata
        };

        using (_logger.BeginScope(state))
        {
            _logger.Log(
                level,
                (cause as ExceptionalError)?.Exception,
                "{RequestName} failed: {ErrorMessage} Cause: {ErrorCause}",
                typeof(TRequest).Name,
                error.Message,
                cause?.Message);
        }

        return response;
    }
}
