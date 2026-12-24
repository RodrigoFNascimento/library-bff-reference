namespace Application.Services.MemberSession;

/// <summary>
/// Interprets the session data of the authenticated member.
/// </summary>
public interface IMemberSessionService
{
    /// <summary>
    /// Checks whether the request was made by an authenticated member.
    /// </summary>
    /// <returns><see langword="true"/> if authenticated; otherwise, <see langword="false"/>.</returns>
    bool IsAuthenticated();

    /// <summary>
    /// Gets the member identifier.
    /// </summary>
    /// <returns>The identifier, or <see langword="null"/> when absent.</returns>
    string? GetMemberId();

    /// <summary>
    /// Gets the session identifier.
    /// </summary>
    /// <returns>The identifier, or <see langword="null"/> when absent.</returns>
    string? GetSessionId();
}
