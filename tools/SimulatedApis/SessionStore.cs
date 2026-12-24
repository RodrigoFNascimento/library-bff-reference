using System.Security.Cryptography;

namespace SimulatedApis;

/// <summary>
/// Stores the member sessions and replaces their refresh tokens on each use.
/// </summary>
/// <remarks>
/// Used tokens are kept to detect reuse, which revokes the session. The sessions do not expire,
/// because they are lost when the process stops.
/// </remarks>
public sealed class SessionStore
{
    private readonly Lock _lock = new();
    private readonly Dictionary<string, Session> _sessionsByToken = [];

    /// <summary>
    /// Starts a session.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <returns>The session, with its first refresh token.</returns>
    public SimulatedSession Start(string memberId)
    {
        lock (_lock)
            return IssueToken(new Session(Guid.NewGuid().ToString(), memberId));
    }

    /// <summary>
    /// Replaces the refresh token of a session, or revokes the session when the token was already used.
    /// </summary>
    /// <param name="refreshToken">Refresh token.</param>
    /// <returns>
    /// The session with the new token, or <see langword="null"/> when the token cannot be used.
    /// </returns>
    public SimulatedSession? Refresh(string refreshToken)
    {
        lock (_lock)
        {
            if (!_sessionsByToken.TryGetValue(refreshToken, out var session))
                return null;

            if (session.CurrentToken == refreshToken)
                return IssueToken(session);

            session.CurrentToken = null;
            return null;
        }
    }

    /// <summary>
    /// Revokes the session of a refresh token, if there is one.
    /// </summary>
    /// <param name="refreshToken">Refresh token.</param>
    public void Revoke(string refreshToken)
    {
        lock (_lock)
        {
            if (_sessionsByToken.TryGetValue(refreshToken, out var session))
                session.CurrentToken = null;
        }
    }

    private SimulatedSession IssueToken(Session session)
    {
        var refreshToken = RandomNumberGenerator.GetHexString(stringLength: 64, lowercase: true);
        session.CurrentToken = refreshToken;
        _sessionsByToken[refreshToken] = session;

        return new SimulatedSession(session.Id, session.MemberId, refreshToken);
    }

    // A session without a current token was revoked.
    private sealed class Session(string id, string memberId)
    {
        public string Id { get; } = id;

        public string MemberId { get; } = memberId;

        public string? CurrentToken { get; set; }
    }
}

/// <summary>
/// Models a member session and its latest refresh token.
/// </summary>
public sealed record SimulatedSession(string Id, string MemberId, string RefreshToken);
