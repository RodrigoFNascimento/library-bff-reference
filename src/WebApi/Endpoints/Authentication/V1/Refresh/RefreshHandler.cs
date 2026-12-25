using Application.Messaging;
using Application.UseCases.Authentication.RefreshSession;
using FluentResults.HttpMapping.Execution;

namespace WebApi.Endpoints.Authentication.V1.Refresh;

/// <summary>
/// Adapts the session renewal to the HTTP contract.
/// </summary>
internal static class RefreshHandler
{
    /// <summary>
    /// Renews the session and converts the result to HTTP.
    /// </summary>
    /// <param name="request">Refresh token.</param>
    /// <param name="httpResponse">HTTP response.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        RefreshTokenRequest request,
        HttpResponse httpResponse,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        // The response contains tokens, which intermediaries must not store.
        httpResponse.Headers.CacheControl = "no-store";

        var refreshSessionResult = await sender.Send(
            new RefreshSessionRequest(request.RefreshToken),
            cancellationToken);

        return httpResultMapper.Map(refreshSessionResult.Map(response => new RefreshResponse(
            response.AccessToken,
            response.TokenType,
            response.ExpiresInSeconds,
            response.IssuedAt,
            response.RefreshToken)));
    }
}
