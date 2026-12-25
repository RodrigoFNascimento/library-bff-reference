using Application.Messaging;
using Application.UseCases.Authentication.RevokeSession;
using FluentResults.HttpMapping.Execution;

namespace WebApi.Endpoints.Authentication.V1.Logout;

/// <summary>
/// Adapts the member logout to the HTTP contract.
/// </summary>
internal static class LogoutHandler
{
    /// <summary>
    /// Revokes the session and converts the result to HTTP.
    /// </summary>
    /// <param name="request">Refresh token.</param>
    /// <param name="sender">Use case mediator.</param>
    /// <param name="httpResultMapper">HTTP result mapper.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The HTTP result.</returns>
    public static async Task<IResult> Handle(
        RefreshTokenRequest request,
        ISender sender,
        IHttpResultMapper httpResultMapper,
        CancellationToken cancellationToken)
    {
        var revokeSessionResult = await sender.Send(
            new RevokeSessionRequest(request.RefreshToken),
            cancellationToken);

        return httpResultMapper.Map(revokeSessionResult);
    }
}
