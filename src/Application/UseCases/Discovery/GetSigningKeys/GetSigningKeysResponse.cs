using Application.Models.Identity;

namespace Application.UseCases.Discovery.GetSigningKeys;

/// <summary>
/// Contains the public keys that validate the access tokens.
/// </summary>
/// <param name="Keys">Active public keys.</param>
public sealed record GetSigningKeysResponse(IReadOnlyList<PublicSigningKey> Keys);
