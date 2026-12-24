using Application.Reasons.Security;
using FluentResults;

namespace Application.Reasons;

/// <summary>
/// Classifies the errors returned by use cases.
/// </summary>
internal static class ErrorExtensions
{
    /// <summary>
    /// Checks whether the error comes from an anticipated check rather than a defect or an outage.
    /// </summary>
    /// <param name="error">Error to evaluate.</param>
    /// <returns><see langword="true"/> if the error is expected; otherwise, <see langword="false"/>.</returns>
    public static bool IsExpected(this IError error) =>
        error
            is BusinessError
            or ClientUpgradeRequiredError
            or ContentNotFoundError
            or SecurityError
            or ValidationError;
}
