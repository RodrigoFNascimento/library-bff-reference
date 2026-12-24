namespace Application.UseCases.Authentication.AuthenticateMember;

/// <summary>
/// Contains the member's access token.
/// </summary>
/// <param name="AccessToken">Access token.</param>
/// <param name="TokenType">Token type.</param>
/// <param name="IssuedAt">Time of issue.</param>
/// <param name="ExpiresInSeconds">Token lifetime, in seconds.</param>
public sealed record AuthenticateMemberResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset IssuedAt,
    int ExpiresInSeconds);
