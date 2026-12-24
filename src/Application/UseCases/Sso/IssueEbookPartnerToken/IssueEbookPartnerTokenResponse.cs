namespace Application.UseCases.Sso.IssueEbookPartnerToken;

/// <summary>
/// Contains the issued SSO token.
/// </summary>
/// <param name="AccessToken">Issued token.</param>
/// <param name="IssuedAt">Time of issue.</param>
/// <param name="ExpiresInSeconds">Token lifetime, in seconds.</param>
public sealed record IssueEbookPartnerTokenResponse(
    string AccessToken,
    DateTimeOffset IssuedAt,
    int ExpiresInSeconds);
