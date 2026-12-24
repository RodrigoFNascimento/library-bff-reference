using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebApi.Constants;

namespace WebApi.Endpoints.Loans.V1;

/// <summary>
/// Contains the PIN required by sensitive operations.
/// </summary>
/// <param name="Pin">Primary card PIN.</param>
public sealed record PinRequest(
    [property: JsonPropertyName("pin")]
    [Display(Name = "pin")]
    [property: Description("Four-digit PIN of the primary card.")]
    [property: Required(ErrorMessage = ValidationErrorMessages.Required)]
    [property: RegularExpression("^[0-9]{4}$", ErrorMessage = ValidationErrorMessages.InvalidFormat)]
    string Pin);
