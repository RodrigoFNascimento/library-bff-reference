using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Loans.V1;

/// <summary>
/// Contains a checkout.
/// </summary>
/// <param name="CheckoutId">Checkout identifier.</param>
/// <param name="Status">Checkout status.</param>
public sealed record CheckoutResponse(
    [property: JsonPropertyName("checkoutId")]
    [property: Description("Checkout identifier.")]
    string CheckoutId,

    [property: JsonPropertyName("status")]
    [property: Description("Status: \"approved\", \"pin-required\", or \"denied\".")]
    string Status);
