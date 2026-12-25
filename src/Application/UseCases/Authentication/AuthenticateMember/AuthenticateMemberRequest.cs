using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Authentication.AuthenticateMember;

/// <summary>
/// Requests the authentication of a member.
/// </summary>
/// <param name="Username">Username.</param>
/// <param name="Password">Password.</param>
public sealed record AuthenticateMemberRequest(
    string Username,
    string Password)
    : IRequest<Result<AuthenticateMemberResponse>>;
