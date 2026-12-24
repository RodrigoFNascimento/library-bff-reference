using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebApi.Constants;

namespace WebApi.Endpoints.Loans.V1.RenewLoan;

/// <summary>
/// Contains the data that authorizes the renewal and makes it safe to repeat.
/// </summary>
/// <param name="Pin">PIN of the member's primary card.</param>
/// <param name="CurrentDueDate">Due date shown to the member before the renewal.</param>
public sealed record RenewLoanRequest(
    [property: JsonPropertyName("pin")]
    [Display(Name = "pin")]
    [property: Description("Four-digit PIN of the primary card.")]
    [property: Required(ErrorMessage = ValidationErrorMessages.Required)]
    [property: RegularExpression("^[0-9]{4}$", ErrorMessage = ValidationErrorMessages.InvalidFormat)]
    string Pin,

    [property: JsonPropertyName("currentDueDate")]
    [Display(Name = "currentDueDate")]
    [property: Description("Due date shown to the member before the renewal. Send the same value when repeating the request.")]
    [property: Required(ErrorMessage = ValidationErrorMessages.Required)]
    DateOnly? CurrentDueDate);
