namespace Application.UseCases.Authentication.RefreshSession;

/// <summary>
/// Contains the new tokens of the renewed session.
/// </summary>
/// <param name="AccessToken">Access token.</param>
/// <param name="TokenType">Token type.</param>
/// <param name="IssuedAt">Time of issue.</param>
/// <param name="ExpiresInSeconds">Access token lifetime, in seconds.</param>
/// <param name="RefreshToken">Token that replaces the one used in the request.</param>
public sealed record RefreshSessionResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset IssuedAt,
    int ExpiresInSeconds,
    string RefreshToken);
