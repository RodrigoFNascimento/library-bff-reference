using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.Identity;

/// <summary>
/// Contains the session started or renewed by the identity API.
/// </summary>
/// <param name="SessionId">Session identifier.</param>
/// <param name="MemberId">Member identifier.</param>
/// <param name="Name">Member name.</param>
/// <param name="RefreshToken">Single-use token that renews the session.</param>
internal sealed record MemberSessionApiResponse(
    [property: JsonPropertyName("sessionId")]
    string SessionId,

    [property: JsonPropertyName("memberId")]
    string MemberId,

    [property: JsonPropertyName("name")]
    string Name,

    [property: JsonPropertyName("refreshToken")]
    string RefreshToken);
