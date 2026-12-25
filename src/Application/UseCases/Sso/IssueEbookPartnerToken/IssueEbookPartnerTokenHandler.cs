using Application.Messaging;
using Application.Services.Cryptography;
using Application.Services.SsoTokenIssuer;
using FluentResults;

namespace Application.UseCases.Sso.IssueEbookPartnerToken;

internal sealed class IssueEbookPartnerTokenHandler
    : IRequestHandler<IssueEbookPartnerTokenRequest, Result<IssueEbookPartnerTokenResponse>>
{
    private readonly ICryptographyService _cryptographyService;
    private readonly ISsoTokenIssuer _ssoTokenIssuer;

    public IssueEbookPartnerTokenHandler(
        ICryptographyService cryptographyService,
        ISsoTokenIssuer ssoTokenIssuer)
    {
        _cryptographyService = cryptographyService;
        _ssoTokenIssuer = ssoTokenIssuer;
    }

    public Task<Result<IssueEbookPartnerTokenResponse>> Handle(
        IssueEbookPartnerTokenRequest request,
        CancellationToken cancellationToken)
    {
        // The partner recognizes the member without knowing the internal identifier.
        var subject = _cryptographyService.Pseudonymize(request.MemberId);

        var issueTokenResult = _ssoTokenIssuer.IssueEbookPartnerToken(subject);

        return Task.FromResult(issueTokenResult.Map(token =>
            new IssueEbookPartnerTokenResponse(token.Value, token.IssuedAt, token.ExpiresInSeconds)));
    }
}
