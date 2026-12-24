namespace WebApi.Constants;

/// <summary>
/// Groups the validation messages for the request format.
/// </summary>
internal static class ValidationErrorMessages
{
    /// <summary>
    /// Message for required fields.
    /// </summary>
    public const string Required = "The '{0}' field is required.";

    /// <summary>
    /// Message for fields with an invalid format.
    /// </summary>
    public const string InvalidFormat = "The '{0}' field has an invalid format.";
}
