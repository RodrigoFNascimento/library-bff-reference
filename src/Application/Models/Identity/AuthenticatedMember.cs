namespace Application.Models.Identity;

/// <summary>
/// Contains the data of an authenticated member.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
/// <param name="Name">Member name.</param>
public sealed record AuthenticatedMember(string MemberId, string Name);
