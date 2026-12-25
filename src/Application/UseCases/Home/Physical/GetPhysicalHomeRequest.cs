using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Home.Physical;

/// <summary>
/// Requests the home screen of the physical collection.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
public sealed record GetPhysicalHomeRequest(string MemberId)
    : IRequest<Result<GetPhysicalHomeResponse>>;
