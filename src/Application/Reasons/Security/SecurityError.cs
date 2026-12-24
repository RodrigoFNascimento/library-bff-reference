using FluentResults;

namespace Application.Reasons.Security;

/// <summary>
/// Indicates that a security check failed.
/// </summary>
/// <param name="message">Description that is safe to show to the member.</param>
/// <param name="failureCode">Code of the failed check.</param>
public sealed class SecurityError(string message, SecurityFailureCode failureCode)
    : Error(message)
{
    /// <summary>
    /// Gets the code of the failed check.
    /// </summary>
    public SecurityFailureCode FailureCode { get; } = failureCode;
}
