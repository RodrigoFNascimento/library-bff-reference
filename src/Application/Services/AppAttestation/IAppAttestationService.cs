using FluentResults;

namespace Application.Services.AppAttestation;

/// <summary>
/// Checks whether a request comes from the genuine app.
/// </summary>
public interface IAppAttestationService
{
    /// <summary>
    /// Validates the attestation token, subject to the attestation feature flag.
    /// </summary>
    /// <param name="attestationToken">Token sent by the app, or an empty string when not provided.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success when the token is valid or attestation is disabled; otherwise, a failure.</returns>
    Task<Result> ValidateAsync(string attestationToken, CancellationToken cancellationToken);
}
