using Application.Messaging;
using Application.Services.AccessTokenIssuer;
using Application.Services.MemberAuthenticator;
using FluentResults;

namespace Application.UseCases.Authentication.AuthenticateMember;

internal sealed class AuthenticateMemberHandler
    : IRequestHandler<AuthenticateMemberRequest, Result<AuthenticateMemberResponse>>
{
    private readonly IAccessTokenIssuer _accessTokenIssuer;
    private readonly IMemberAuthenticator _memberAuthenticator;

    public AuthenticateMemberHandler(
        IAccessTokenIssuer accessTokenIssuer,
        IMemberAuthenticator memberAuthenticator)
    {
        _accessTokenIssuer = accessTokenIssuer;
        _memberAuthenticator = memberAuthenticator;
    }

    public async Task<Result<AuthenticateMemberResponse>> Handle(
        AuthenticateMemberRequest request,
        CancellationToken cancellationToken)
    {
        var authenticateResult = await _memberAuthenticator.AuthenticateAsync(
            request.Username,
            request.Password,
            cancellationToken);

        return authenticateResult.Bind(session => _accessTokenIssuer
            .Issue(session.Member, session.SessionId)
            .Map(token => new AuthenticateMemberResponse(
                token.Value,
                TokenType: "Bearer",
                token.IssuedAt,
                token.ExpiresInSeconds,
                session.RefreshToken)));
    }
}
