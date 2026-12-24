using Domain.Branches;

namespace Application.UseCases.Branches.GetOpeningHours;

/// <summary>
/// Contains the opening hours of a branch.
/// </summary>
/// <param name="Days">Opening hours sorted from Sunday to Saturday.</param>
public sealed record GetOpeningHoursResponse(IReadOnlyList<OpeningHours> Days);
