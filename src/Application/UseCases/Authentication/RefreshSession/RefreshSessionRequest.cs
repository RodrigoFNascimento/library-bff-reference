using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Authentication.RefreshSession;

/// <summary>
/// Requests the renewal of a member session.
/// </summary>
/// <param name="RefreshToken">Latest refresh token of the session.</param>
public sealed record RefreshSessionRequest(string RefreshToken)
    : IRequest<Result<RefreshSessionResponse>>;
