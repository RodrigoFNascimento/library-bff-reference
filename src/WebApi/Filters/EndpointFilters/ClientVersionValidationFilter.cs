using Application.Models.Client;
using Application.Providers;
using Application.Reasons;
using Application.Services.ClientVersion;
using FluentResults;
using FluentResults.HttpMapping.Execution;

namespace WebApi.Filters.EndpointFilters;

/// <summary>
/// Stops requests from app versions that are not allowed.
/// </summary>
internal sealed class ClientVersionValidationFilter : IEndpointFilter
{
    private readonly IClientVersionService _clientVersionService;
    private readonly IHttpContextProvider _httpContextProvider;
    private readonly IHttpResultMapper _httpResultMapper;
    private readonly ILogger<ClientVersionValidationFilter> _logger;

    public ClientVersionValidationFilter(
        IClientVersionService clientVersionService,
        IHttpContextProvider httpContextProvider,
        IHttpResultMapper httpResultMapper,
        ILogger<ClientVersionValidationFilter> logger)
    {
        _clientVersionService = clientVersionService;
        _httpContextProvider = httpContextProvider;
        _httpResultMapper = httpResultMapper;
        _logger = logger;
    }

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        _ = SemanticVersion.TryParse(_httpContextProvider.GetClientVersion(), out var clientVersion);

        var checkResult = await _clientVersionService.CheckAsync(
            _httpContextProvider.GetClientPlatform(),
            clientVersion,
            context.HttpContext.RequestAborted);

        if (checkResult.IsSuccess)
            return await next(context);

        LogFailure(checkResult.Errors[0]);

        return _httpResultMapper.Map(checkResult);
    }

    private void LogFailure(IError error)
    {
        var level = error is BusinessError or ClientUpgradeRequiredError or ValidationError
            ? LogLevel.Warning
            : LogLevel.Error;

        if (!_logger.IsEnabled(level))
            return;

        var cause = error.Reasons.Count > 0 ? error.Reasons[0] : null;

        _logger.Log(
            level,
            (cause as ExceptionalError)?.Exception,
            "App version not validated: {ErrorMessage} Cause: {ErrorCause}",
            error.Message,
            cause?.Message);
    }
}
