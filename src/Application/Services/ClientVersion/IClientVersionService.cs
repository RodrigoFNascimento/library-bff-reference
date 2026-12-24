using Application.Models.Client;
using FluentResults;

namespace Application.Services.ClientVersion;

/// <summary>
/// Controls which app versions can use the API.
/// </summary>
public interface IClientVersionService
{
    /// <summary>
    /// Checks whether the app version is allowed.
    /// </summary>
    /// <param name="clientPlatform">Platform provided by the app.</param>
    /// <param name="clientVersion">Version provided by the app.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success when the version is allowed; otherwise, a failure.</returns>
    Task<Result> CheckAsync(
        string clientPlatform,
        SemanticVersion? clientVersion,
        CancellationToken cancellationToken);
}
