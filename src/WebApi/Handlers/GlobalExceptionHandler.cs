using Application.Services.SpanEnricher;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Handlers;

/// <summary>
/// Logs unhandled exceptions and responds without revealing internal details.
/// </summary>
internal sealed class GlobalExceptionHandler : IExceptionHandler
{
    /// <summary>
    /// Public title of internal failures.
    /// </summary>
    public const string Title = "An unexpected internal error occurred.";

    /// <summary>
    /// Public description of internal failures.
    /// </summary>
    public const string Detail = "Try again later.";

    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ISpanEnricher _spanEnricher;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetailsService,
        ISpanEnricher spanEnricher)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
        _spanEnricher = spanEnricher;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Unhandled exception: {ErrorMessage}", exception.Message);
        _spanEnricher.EnrichWithException(exception);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        // The exception is not passed to the context so that it is never serialized in the response.
        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = Title,
                Detail = Detail
            }
        });
    }
}
