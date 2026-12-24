namespace Application.Reasons.Security;

/// <summary>
/// Groups the failure codes of the security checks.
/// </summary>
public static class SecurityFailures
{
    /// <summary>
    /// The login or the PIN is temporarily blocked after too many invalid attempts.
    /// </summary>
    public static readonly SecurityFailureCode AuthenticationTemporarilyBlocked =
        new("security.authentication_temporarily_blocked");

    /// <summary>
    /// The app could not prove that it is genuine.
    /// </summary>
    public static readonly SecurityFailureCode InvalidAppAttestation =
        new("security.invalid_app_attestation");

    /// <summary>
    /// The member credentials are invalid.
    /// </summary>
    public static readonly SecurityFailureCode InvalidCredentials =
        new("security.invalid_credentials");

    /// <summary>
    /// The provided PIN is invalid.
    /// </summary>
    public static readonly SecurityFailureCode InvalidPin =
        new("security.invalid_pin");

    /// <summary>
    /// The refresh token is unknown, expired, revoked, or already used.
    /// </summary>
    public static readonly SecurityFailureCode InvalidRefreshToken =
        new("security.invalid_refresh_token");
}
