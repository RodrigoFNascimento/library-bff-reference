using Application.Services.UserAgentParser;

namespace Application.Services.SpanEnricher;

/// <summary>
/// Adds application data to the current span without exposing the observability tool.
/// </summary>
public interface ISpanEnricher
{
    /// <summary>
    /// Records an authentication attempt.
    /// </summary>
    /// <param name="memberId">Member identifier, when known.</param>
    /// <param name="wasAuthenticated">Indicates whether authentication succeeded.</param>
    void AddAuthenticationEvent(string? memberId, bool wasAuthenticated);

    /// <summary>
    /// Adds an exception.
    /// </summary>
    /// <param name="exception">Exception that occurred.</param>
    void EnrichWithException(Exception exception);

    /// <summary>
    /// Adds the member and the session.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="sessionId">Session identifier.</param>
    void EnrichWithMember(string? memberId, string? sessionId);

    /// <summary>
    /// Adds the identifiers of an SSO token, without including the token.
    /// </summary>
    /// <param name="tokenId">Token identifier.</param>
    /// <param name="keyId">Signing key identifier.</param>
    /// <param name="subject">Member pseudonym.</param>
    void EnrichWithSsoToken(string tokenId, string keyId, string subject);

    /// <summary>
    /// Adds the User-Agent data.
    /// </summary>
    /// <param name="userAgentInfo">Data extracted from the User-Agent.</param>
    void EnrichWithUserAgent(UserAgentInfo userAgentInfo);

    /// <summary>
    /// Sets the error status.
    /// </summary>
    /// <param name="description">Error description.</param>
    void SetErrorStatus(string description);

    /// <summary>
    /// Sets the success status.
    /// </summary>
    void SetSuccessStatus();
}
