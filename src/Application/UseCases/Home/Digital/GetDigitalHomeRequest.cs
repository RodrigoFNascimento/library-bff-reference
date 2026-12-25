using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Home.Digital;

/// <summary>
/// Requests the home screen of the digital collection.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
public sealed record GetDigitalHomeRequest(string MemberId)
    : IRequest<Result<GetDigitalHomeResponse>>;
