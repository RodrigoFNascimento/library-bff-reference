using Application.Messaging;
using Application.Repositories;
using Application.Services.AccessTokenIssuer;
using FluentResults;

namespace Application.UseCases.Authentication.RefreshSession;

internal sealed class RefreshSessionHandler
    : IRequestHandler<RefreshSessionRequest, Result<RefreshSessionResponse>>
{
    private readonly IAccessTokenIssuer _accessTokenIssuer;
    private readonly IIdentityRepository _identityRepository;

    public RefreshSessionHandler(
        IAccessTokenIssuer accessTokenIssuer,
        IIdentityRepository identityRepository)
    {
        _accessTokenIssuer = accessTokenIssuer;
        _identityRepository = identityRepository;
    }

    public async Task<Result<RefreshSessionResponse>> Handle(
        RefreshSessionRequest request,
        CancellationToken cancellationToken)
    {
        var refreshSessionResult = await _identityRepository.RefreshSessionAsync(
            request.RefreshToken,
            cancellationToken);

        return refreshSessionResult.Bind(session => _accessTokenIssuer
            .Issue(session.Member, session.SessionId)
            .Map(token => new RefreshSessionResponse(
                token.Value,
                TokenType: "Bearer",
                token.IssuedAt,
                token.ExpiresInSeconds,
                session.RefreshToken)));
    }
}
