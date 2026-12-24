using FluentResults;

namespace Application.Reasons;

/// <summary>
/// Indicates that the requested resource was not found.
/// </summary>
/// <param name="message">Description that is safe to show to the member.</param>
public sealed class ContentNotFoundError(string message = "No content found.")
    : Error(message);
