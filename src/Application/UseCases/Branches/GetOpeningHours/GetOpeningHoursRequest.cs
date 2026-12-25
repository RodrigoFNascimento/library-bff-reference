using Application.Messaging;
using FluentResults;

namespace Application.UseCases.Branches.GetOpeningHours;

/// <summary>
/// Requests the opening hours of a branch.
/// </summary>
/// <param name="BranchId">Branch identifier.</param>
public sealed record GetOpeningHoursRequest(string BranchId)
    : IRequest<Result<GetOpeningHoursResponse>>;
