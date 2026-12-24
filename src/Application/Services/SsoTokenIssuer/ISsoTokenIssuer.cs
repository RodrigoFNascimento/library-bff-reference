using Application.Models.Identity;
using FluentResults;

namespace Application.Services.SsoTokenIssuer;

/// <summary>
/// Issues Single Sign-On (SSO) tokens for partner systems.
/// </summary>
public interface ISsoTokenIssuer
{
    /// <summary>
    /// Checks whether the signing certificate can be used.
    /// </summary>
    /// <returns>Success when the certificate is valid; otherwise, a failure.</returns>
    Result CheckHealth();

    /// <summary>
    /// Issues a token for the e-book partner platform.
    /// </summary>
    /// <param name="subject">Member pseudonym.</param>
    /// <returns>The issued token, or a failure.</returns>
    Result<IssuedToken> IssueEbookPartnerToken(string subject);
}
