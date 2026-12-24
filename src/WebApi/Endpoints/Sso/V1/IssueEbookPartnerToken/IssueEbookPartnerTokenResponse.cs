using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Sso.V1.IssueEbookPartnerToken;

/// <summary>
/// Contains the issued SSO token.
/// </summary>
/// <param name="AccessToken">Issued token.</param>
/// <param name="ExpiresIn">Lifetime, in seconds.</param>
/// <param name="IssuedAt">Time of issue.</param>
public sealed record IssueEbookPartnerTokenResponse(
    [property: JsonPropertyName("access_token")]
    [property: Description("Issued token.")]
    string AccessToken,

    [property: JsonPropertyName("expires_in")]
    [property: Description("Token lifetime, in seconds.")]
    int ExpiresIn,

    [property: JsonPropertyName("issued_at")]
    [property: Description("Time of issue.")]
    DateTimeOffset IssuedAt);
