using Application.Models.Client;
using FluentResults;

namespace Application.Reasons;

/// <summary>
/// Indicates that the client app must be updated.
/// </summary>
/// <param name="minimumVersion">Lowest accepted version.</param>
public sealed class ClientUpgradeRequiredError(SemanticVersion minimumVersion)
    : Error("Update the app to continue.")
{
    /// <summary>
    /// Gets the lowest accepted version.
    /// </summary>
    public SemanticVersion MinimumVersion { get; } = minimumVersion;
}
