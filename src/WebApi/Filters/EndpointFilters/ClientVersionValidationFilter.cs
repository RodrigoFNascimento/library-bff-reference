using Application.Models.Client;
using Application.Providers;
using Application.Services.ClientVersion;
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

        _logger.LogWarning(
            "App version not validated: {ErrorMessage}",
            checkResult.Errors[0].Message);

        return _httpResultMapper.Map(checkResult);
    }
}
