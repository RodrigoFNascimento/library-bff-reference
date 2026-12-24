using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Authentication.V1.Login;

/// <summary>
/// Contains the member's access token.
/// </summary>
/// <param name="AccessToken">Access token.</param>
/// <param name="TokenType">Token type.</param>
/// <param name="ExpiresIn">Lifetime, in seconds.</param>
/// <param name="IssuedAt">Time of issue.</param>
public sealed record LoginResponse(
    [property: JsonPropertyName("access_token")]
    [property: Description("Access token.")]
    string AccessToken,

    [property: JsonPropertyName("token_type")]
    [property: Description("Token type.")]
    string TokenType,

    [property: JsonPropertyName("expires_in")]
    [property: Description("Token lifetime, in seconds.")]
    int ExpiresIn,

    [property: JsonPropertyName("issued_at")]
    [property: Description("Time of issue.")]
    DateTimeOffset IssuedAt);
