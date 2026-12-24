using Application.Providers;
using Application.Reasons;
using Application.Reasons.Security;
using Application.Services.AppAttestation;
using FluentResults;
using FluentResults.HttpMapping.Execution;

namespace WebApi.Filters.EndpointFilters;

/// <summary>
/// Stops requests that do not prove they come from the genuine app.
/// </summary>
internal sealed class AppAttestationFilter : IEndpointFilter
{
    private readonly IAppAttestationService _appAttestationService;
    private readonly IHttpContextProvider _httpContextProvider;
    private readonly IHttpResultMapper _httpResultMapper;
    private readonly ILogger<AppAttestationFilter> _logger;

    public AppAttestationFilter(
        IAppAttestationService appAttestationService,
        IHttpContextProvider httpContextProvider,
        IHttpResultMapper httpResultMapper,
        ILogger<AppAttestationFilter> logger)
    {
        _appAttestationService = appAttestationService;
        _httpContextProvider = httpContextProvider;
        _httpResultMapper = httpResultMapper;
        _logger = logger;
    }

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var validateResult = await _appAttestationService.ValidateAsync(
            _httpContextProvider.GetClientAttestation(),
            context.HttpContext.RequestAborted);

        if (validateResult.IsSuccess)
            return await next(context);

        LogFailure(validateResult.Errors[0]);

        return _httpResultMapper.Map(validateResult);
    }

    private void LogFailure(IError error)
    {
        var level = error is SecurityError or ValidationError ? LogLevel.Warning : LogLevel.Error;

        if (!_logger.IsEnabled(level))
            return;

        var cause = error.Reasons.Count > 0 ? error.Reasons[0] : null;

        _logger.Log(
            level,
            (cause as ExceptionalError)?.Exception,
            "App attestation not validated: {ErrorMessage} Cause: {ErrorCause}",
            error.Message,
            cause?.Message);
    }
}
