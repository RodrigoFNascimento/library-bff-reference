namespace Application.Models.Identity;

/// <summary>
/// Contains a token issued by the application.
/// </summary>
/// <param name="Value">Serialized token.</param>
/// <param name="IssuedAt">Time of issue.</param>
/// <param name="ExpiresInSeconds">Token lifetime, in seconds.</param>
public sealed record IssuedToken(
    string Value,
    DateTimeOffset IssuedAt,
    int ExpiresInSeconds);
