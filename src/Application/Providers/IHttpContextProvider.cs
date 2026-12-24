using System.Security.Claims;

namespace Application.Providers;

/// <summary>
/// Provides raw data from the current HTTP request, without interpreting it.
/// </summary>
public interface IHttpContextProvider
{
    /// <summary>
    /// Gets the client app attestation token.
    /// </summary>
    /// <returns>The token, or an empty string when not provided.</returns>
    string GetClientAttestation();

    /// <summary>
    /// Gets the client app platform.
    /// </summary>
    /// <returns>The platform, or an empty string when not provided.</returns>
    string GetClientPlatform();

    /// <summary>
    /// Gets the client app version.
    /// </summary>
    /// <returns>The version, or an empty string when not provided.</returns>
    string GetClientVersion();

    /// <summary>
    /// Gets the identity associated with the request.
    /// </summary>
    /// <returns>The identity, or <see langword="null"/> outside an HTTP request.</returns>
    ClaimsPrincipal? GetUser();
}
