namespace Application.Models.Identity;

/// <summary>
/// Contains a member session started or renewed by the identity service.
/// </summary>
/// <param name="SessionId">Session identifier, which does not change when the session is renewed.</param>
/// <param name="Member">Session owner.</param>
/// <param name="RefreshToken">Single-use token that renews the session.</param>
public sealed record AuthenticatedSession(
    string SessionId,
    AuthenticatedMember Member,
    string RefreshToken);
