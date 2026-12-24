using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.Identity;

/// <summary>
/// Contains the member authenticated by the identity API.
/// </summary>
/// <param name="MemberId">Member identifier.</param>
/// <param name="Name">Member name.</param>
internal sealed record AuthenticateMemberApiResponse(
    [property: JsonPropertyName("memberId")]
    string MemberId,

    [property: JsonPropertyName("name")]
    string Name);
