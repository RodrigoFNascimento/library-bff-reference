using Application.Models.Identity;
using FluentResults;

namespace Application.Services.SigningKeys;

/// <summary>
/// Provides the public keys that validate the access tokens.
/// </summary>
public interface IPublicSigningKeyProvider
{
    /// <summary>
    /// Gets the public part of the current signing key.
    /// </summary>
    /// <returns>The public key, or a failure when the signing certificate cannot be used.</returns>
    Result<PublicSigningKey> GetPublicKey();
}
