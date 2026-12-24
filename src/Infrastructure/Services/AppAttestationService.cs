using Application.Constants;
using Application.Reasons;
using Application.Reasons.Security;
using Application.Services.AppAttestation;
using FluentResults;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

/// <summary>
/// Validates attestation tokens signed by the provider, using only its public keys.
/// </summary>
internal sealed class AppAttestationService : IAppAttestationService
{
    private readonly IFeatureManager _featureManager;
    private readonly BaseConfigurationManager _keyManager;
    private readonly AppAttestationSettings _settings;

    public AppAttestationService(
        IFeatureManager featureManager,
        [FromKeyedServices(AppAttestationSettings.SectionName)] BaseConfigurationManager keyManager,
        IOptions<AppAttestationSettings> options)
    {
        _featureManager = featureManager;
        _keyManager = keyManager;
        _settings = options.Value;
    }

    public async Task<Result> ValidateAsync(string attestationToken, CancellationToken cancellationToken)
    {
        if (!await _featureManager.IsEnabledAsync(FeatureFlags.AppAttestation, cancellationToken))
            return Result.Ok();

        if (string.IsNullOrWhiteSpace(attestationToken))
            return new ValidationError(
                HttpHeaderNames.ClientAttestation,
                $"The '{HttpHeaderNames.ClientAttestation}' header is required.");

        try
        {
            // Without this call, missing keys would be reported as an invalid token.
            await _keyManager.GetBaseConfigurationAsync(cancellationToken);
        }
        catch (InvalidOperationException exception)
        {
            return new Error("The keys of the attestation provider are unavailable.").CausedBy(exception);
        }

        var validation = await new JsonWebTokenHandler().ValidateTokenAsync(
            attestationToken,
            new TokenValidationParameters
            {
                ConfigurationManager = _keyManager,
                ValidIssuer = _settings.Issuer,
                ValidAudience = _settings.Audience,
                ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
                ValidTypes = [JwtConstants.HeaderType],
                ClockSkew = TimeSpan.FromSeconds(30)
            });

        if (!validation.IsValid)
            return CreateInvalidTokenError().CausedBy(validation.Exception);

        // The provider may also attest other apps of the same organization.
        return _settings.AppIds.Contains(((JsonWebToken)validation.SecurityToken).Subject)
            ? Result.Ok()
            : CreateInvalidTokenError().CausedBy("The token was issued to an app that is not allowed.");
    }

    private static SecurityError CreateInvalidTokenError() =>
        new("The app could not be verified.", SecurityFailures.InvalidAppAttestation);
}
