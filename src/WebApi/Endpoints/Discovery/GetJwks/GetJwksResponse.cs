using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Discovery.GetJwks;

/// <summary>
/// Contains the set of public keys.
/// </summary>
/// <param name="Keys">Active public keys.</param>
public sealed record GetJwksResponse(
    [property: JsonPropertyName("keys")]
    [property: Description("Active public keys.")]
    IReadOnlyList<JsonWebKeyResponse> Keys);
