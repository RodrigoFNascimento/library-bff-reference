using System.Security.Claims;

namespace WebApi.Extensions;

/// <summary>
/// Extracts data from the authenticated identity.
/// </summary>
internal static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Gets the identifier of the authenticated member.
    /// </summary>
    /// <param name="user">Authenticated identity.</param>
    /// <returns>The member identifier.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the token does not contain the <c>sub</c> claim, which indicates an issuance defect.
    /// </exception>
    public static string GetMemberId(this ClaimsPrincipal user) =>
        user.FindFirst("sub")?.Value
        ?? throw new InvalidOperationException("The token does not contain the member identifier.");
}
