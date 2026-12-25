using Application.Models.Identity;
using FluentResults;

namespace Application.Services.SigningKeys;

/// <summary>
/// Provides the public keys that validate the access tokens.
/// </summary>
public interface IPublicSigningKeyProvider
{
    /// <summary>
    /// Gets the public part of the current signing key and of the ones that are replacing it or were replaced.
    /// </summary>
    /// <returns>The public keys, or a failure when a certificate cannot be used.</returns>
    Result<IReadOnlyList<PublicSigningKey>> GetPublicKeys();
}
