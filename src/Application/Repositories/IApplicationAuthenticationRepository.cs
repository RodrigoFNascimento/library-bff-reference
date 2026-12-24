using FluentResults;

namespace Application.Repositories;

/// <summary>
/// Gets the tokens the application uses to access downstream APIs.
/// </summary>
public interface IApplicationAuthenticationRepository
{
    /// <summary>
    /// Gets a token through the OAuth 2.0 client credentials flow.
    /// </summary>
    /// <param name="bypassCache">Indicates whether the cached token must be ignored.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The access token, or a failure.</returns>
    Task<Result<string>> AuthenticateAsync(bool bypassCache, CancellationToken cancellationToken);
}
