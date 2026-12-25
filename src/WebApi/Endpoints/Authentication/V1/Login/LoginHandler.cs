using Application.Messaging;
using Application.UseCases.Authentication.AuthenticateMember;
using FluentResults.HttpMapping.Execution;

namespace WebApi.Endpoints.Authentication.V1.Login;

/// <summary>
/// Adapts the member login to the HTTP contract.
/// </summary>
internal static class LoginHandler
{
    /// <summary>
    /// Authenticates the member and converts the result to HTTP.
    /// </summary>
    /// <param name="request">Member credentials.</param>
    /// <param name="httpResponse">HTTP response.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        LoginRequest request,
        HttpResponse httpResponse,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        // The response contains tokens, which intermediaries must not store.
        httpResponse.Headers.CacheControl = "no-store";

        var authenticateMemberResult = await sender.Send(
            new AuthenticateMemberRequest(request.Username, request.Password),
            cancellationToken);

        return httpResultMapper.Map(authenticateMemberResult.Map(response => new LoginResponse(
            response.AccessToken,
            response.TokenType,
            response.ExpiresInSeconds,
            response.IssuedAt,
            response.RefreshToken)));
    }
}
