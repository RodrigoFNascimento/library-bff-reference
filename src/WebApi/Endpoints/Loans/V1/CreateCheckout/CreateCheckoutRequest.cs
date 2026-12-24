using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebApi.Constants;

namespace WebApi.Endpoints.Loans.V1.CreateCheckout;

/// <summary>
/// Contains the checkout data.
/// </summary>
/// <param name="BookId">Book identifier.</param>
public sealed record CreateCheckoutRequest(
    [property: JsonPropertyName("bookId")]
    [Display(Name = "bookId")]
    [property: Description("Book identifier.")]
    [property: Required(ErrorMessage = ValidationErrorMessages.Required)]
    string BookId);
