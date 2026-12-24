using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Authentication.V1.Login;

/// <summary>
/// Contains the tokens of the started session.
/// </summary>
/// <param name="AccessToken">Access token.</param>
/// <param name="TokenType">Token type.</param>
/// <param name="ExpiresIn">Access token lifetime, in seconds.</param>
/// <param name="IssuedAt">Time of issue.</param>
/// <param name="RefreshToken">Single-use token that renews the session.</param>
public sealed record LoginResponse(
    [property: JsonPropertyName("access_token")]
    [property: Description("Access token.")]
    string AccessToken,

    [property: JsonPropertyName("token_type")]
    [property: Description("Token type.")]
    string TokenType,

    [property: JsonPropertyName("expires_in")]
    [property: Description("Access token lifetime, in seconds.")]
    int ExpiresIn,

    [property: JsonPropertyName("issued_at")]
    [property: Description("Time of issue.")]
    DateTimeOffset IssuedAt,

    [property: JsonPropertyName("refresh_token")]
    [property: Description("Single-use token that renews the session.")]
    string RefreshToken);
