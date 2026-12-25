using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Authentication.RevokeSession;

/// <summary>
/// Requests the revocation of a member session.
/// </summary>
/// <param name="RefreshToken">Refresh token of the session.</param>
public sealed record RevokeSessionRequest(string RefreshToken) : IRequest<Result>;
