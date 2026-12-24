using Application.Repositories;
using FluentResults;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;

namespace Infrastructure.ExternalApis;

/// <summary>
/// Adds the application token to requests sent to a downstream API.
/// </summary>
internal sealed class ApplicationAuthenticationHandler : DelegatingHandler
{
    private readonly IApplicationAuthenticationRepository _authenticationRepository;
    private readonly ILogger<ApplicationAuthenticationHandler> _logger;

    public ApplicationAuthenticationHandler(
        IApplicationAuthenticationRepository authenticationRepository,
        ILogger<ApplicationAuthenticationHandler> logger)
    {
        _authenticationRepository = authenticationRepository;
        _logger = logger;
    }

    /// <summary>
    /// Gets a token and sets it in the request's <c>Authorization</c> header.
    /// </summary>
    /// <param name="request">Request that will receive the token.</param>
    /// <param name="authenticationRepository">Repository that gets the token.</param>
    /// <param name="bypassCache">Indicates whether the cached token must be ignored.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The authentication result.</returns>
    public static async Task<Result> AuthenticateAsync(
        HttpRequestMessage request,
        IApplicationAuthenticationRepository authenticationRepository,
        bool bypassCache,
        CancellationToken cancellationToken)
    {
        var authenticateResult = await authenticationRepository.AuthenticateAsync(bypassCache, cancellationToken);

        if (authenticateResult.IsSuccess)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authenticateResult.Value);

        return authenticateResult.ToResult();
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!request.IsHealthCheck())
        {
            var authenticateResult = await AuthenticateAsync(
                request,
                _authenticationRepository,
                bypassCache: false,
                cancellationToken);

            if (authenticateResult.IsFailed)
                _logger.LogError(
                    "Failed to authenticate the application: {ErrorMessage}",
                    authenticateResult.Errors[0].Message);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
