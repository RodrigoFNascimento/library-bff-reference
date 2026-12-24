using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebApi.Constants;

namespace WebApi.Endpoints.Authentication.V1.Login;

/// <summary>
/// Contains the member credentials.
/// </summary>
/// <param name="Username">Username.</param>
/// <param name="Password">Password.</param>
public sealed record LoginRequest(
    [property: JsonPropertyName("username")]
    [Display(Name = "username")]
    [property: Description("Username.")]
    [property: Required(ErrorMessage = ValidationErrorMessages.Required)]
    string Username,

    [property: JsonPropertyName("password")]
    [Display(Name = "password")]
    [property: Description("Password.")]
    [property: Required(ErrorMessage = ValidationErrorMessages.Required)]
    string Password);
