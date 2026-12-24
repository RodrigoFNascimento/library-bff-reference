using FluentResults;

namespace Application.Reasons;

/// <summary>
/// Indicates that a business rule was not met.
/// </summary>
/// <param name="message">Description that is safe to show to the member.</param>
public sealed class BusinessError(
    string message = "This operation cannot be performed at the moment.")
    : Error(message);
