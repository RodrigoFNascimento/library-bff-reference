using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebApi.Constants;

namespace WebApi.Endpoints.Authentication.V1;

/// <summary>
/// Contains the refresh token that identifies the session.
/// </summary>
/// <param name="RefreshToken">Latest refresh token received by the app.</param>
public sealed record RefreshTokenRequest(
    [property: JsonPropertyName("refresh_token")]
    [Display(Name = "refresh_token")]
    [property: Description("Latest refresh token received by the app.")]
    [property: Required(ErrorMessage = ValidationErrorMessages.Required)]
    string RefreshToken);
