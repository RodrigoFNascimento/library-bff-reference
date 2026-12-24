using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.Fines;

/// <summary>
/// Contains a fine received from the fines API.
/// </summary>
/// <param name="FineId">Fine identifier.</param>
/// <param name="Description">Reason for the charge.</param>
/// <param name="Amount">Amount due.</param>
internal sealed record FineApiResponse(
    [property: JsonPropertyName("fineId")]
    string FineId,

    [property: JsonPropertyName("reason")]
    string Description,

    [property: JsonPropertyName("amount")]
    decimal Amount);
