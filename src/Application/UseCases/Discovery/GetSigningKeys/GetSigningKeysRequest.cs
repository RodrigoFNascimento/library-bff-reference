using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Discovery.GetSigningKeys;

/// <summary>
/// Requests the public keys that validate the access tokens.
/// </summary>
public sealed record GetSigningKeysRequest : IRequest<Result<GetSigningKeysResponse>>;
