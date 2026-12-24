using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.ApplicationAuthentication;

/// <summary>
/// Contains the token received from the identity API.
/// </summary>
/// <param name="AccessToken">Access token.</param>
/// <param name="ExpiresIn">Token lifetime, in seconds.</param>
internal sealed record TokenApiResponse(
    [property: JsonPropertyName("access_token")]
    string AccessToken,

    [property: JsonPropertyName("expires_in")]
    int ExpiresIn);
