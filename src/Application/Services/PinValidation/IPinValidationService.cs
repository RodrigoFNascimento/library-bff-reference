using FluentResults;

namespace Application.Services.PinValidation;

/// <summary>
/// Validates the PIN of a member's primary card.
/// </summary>
public interface IPinValidationService
{
    /// <summary>
    /// Checks the provided PIN, subject to the validation feature flag.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="pin">Provided PIN.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success when the PIN is valid or validation is disabled; otherwise, a failure.</returns>
    Task<Result> ValidateAsync(string memberId, string pin, CancellationToken cancellationToken);
}
