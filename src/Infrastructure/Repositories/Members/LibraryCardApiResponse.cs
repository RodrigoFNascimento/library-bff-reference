using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.Members;

/// <summary>
/// Contains a card received from the member API.
/// </summary>
/// <param name="Number">Card number.</param>
/// <param name="HolderName">Holder name.</param>
/// <param name="Status">Card status.</param>
/// <param name="IsDependent">Indicates whether it belongs to a dependent.</param>
/// <param name="ExpiresOn">Expiration date.</param>
internal sealed record LibraryCardApiResponse(
    [property: JsonPropertyName("cardNumber")]
    string Number,

    [property: JsonPropertyName("holderName")]
    string HolderName,

    [property: JsonPropertyName("status")]
    string Status,

    [property: JsonPropertyName("isDependent")]
    bool IsDependent,

    [property: JsonPropertyName("expiryDate")]
    DateOnly ExpiresOn);
