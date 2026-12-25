using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Sso.IssueEbookPartnerToken;

/// <summary>
/// Requests an SSO token for the e-book partner platform.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
public sealed record IssueEbookPartnerTokenRequest(string MemberId)
    : IRequest<Result<IssueEbookPartnerTokenResponse>>;
