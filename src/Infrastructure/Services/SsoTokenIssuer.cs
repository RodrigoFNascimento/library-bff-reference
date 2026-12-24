using Application.Models.Identity;
using Application.Services.SpanEnricher;
using Application.Services.SsoTokenIssuer;
using FluentResults;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

/// <summary>
/// Issues tokens signed with an asymmetric key, which the partner validates with only the public certificate.
/// </summary>
internal sealed class SsoTokenIssuer : ISsoTokenIssuer
{
    private readonly SigningCertificateProvider _certificateProvider;
    private readonly EbookPartnerSettings _settings;
    private readonly ISpanEnricher _spanEnricher;
    private readonly TimeProvider _timeProvider;

    public SsoTokenIssuer(
        [FromKeyedServices(EbookPartnerSettings.SectionName)] SigningCertificateProvider certificateProvider,
        IOptions<EbookPartnerSettings> options,
        ISpanEnricher spanEnricher,
        TimeProvider timeProvider)
    {
        _certificateProvider = certificateProvider;
        _settings = options.Value;
        _spanEnricher = spanEnricher;
        _timeProvider = timeProvider;
    }

    public Result CheckHealth() => _certificateProvider.GetCertificate().ToResult();

    public Result<IssuedToken> IssueEbookPartnerToken(string subject)
    {
        var getCertificateResult = _certificateProvider.GetCertificate();

        if (getCertificateResult.IsFailed)
            return getCertificateResult.ToResult();

        var signingKey = new X509SecurityKey(getCertificateResult.Value);
        var issuedAt = _timeProvider.GetUtcNow();
        var tokenId = Guid.NewGuid().ToString();

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            IssuedAt = issuedAt.UtcDateTime,
            NotBefore = issuedAt.UtcDateTime,
            Expires = issuedAt.AddSeconds(_settings.LifetimeSeconds).UtcDateTime,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = subject,
                [JwtRegisteredClaimNames.Jti] = tokenId,
                [JwtRegisteredClaimNames.Azp] = _settings.AuthorizedParty,
                [JwtRegisteredClaimNames.Amr] = new[] { "pwd", "sso" }
            },
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.RsaSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        _spanEnricher.EnrichWithSsoToken(tokenId, signingKey.KeyId, subject);

        return new IssuedToken(token, issuedAt, _settings.LifetimeSeconds);
    }
}
