namespace Application.UseCases.Authentication.AuthenticateMember;

/// <summary>
/// Contains the tokens of the started session.
/// </summary>
/// <param name="AccessToken">Access token.</param>
/// <param name="TokenType">Token type.</param>
/// <param name="IssuedAt">Time of issue.</param>
/// <param name="ExpiresInSeconds">Access token lifetime, in seconds.</param>
/// <param name="RefreshToken">Single-use token that renews the session.</param>
public sealed record AuthenticateMemberResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset IssuedAt,
    int ExpiresInSeconds,
    string RefreshToken);
