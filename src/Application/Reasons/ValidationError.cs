using FluentResults;

namespace Application.Reasons;

/// <summary>
/// Indicates that the request data has an invalid format.
/// </summary>
/// <param name="errors">Violation messages grouped by field name.</param>
public sealed class ValidationError(IDictionary<string, string[]> errors)
    : Error("Invalid request data.")
{
    /// <summary>
    /// Creates an error for a single field.
    /// </summary>
    /// <param name="field">Name of the invalid field.</param>
    /// <param name="message">Description of the violation.</param>
    public ValidationError(string field, string message)
        : this(new Dictionary<string, string[]> { [field] = [message] })
    {
    }

    /// <summary>
    /// Gets the violation messages grouped by field name.
    /// </summary>
    public IDictionary<string, string[]> Errors { get; } = errors;
}
