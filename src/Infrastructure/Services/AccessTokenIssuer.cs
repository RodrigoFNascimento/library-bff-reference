using Application.Models.Identity;
using Application.Services.AccessTokenIssuer;
using FluentResults;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

/// <summary>
/// Issues tokens signed with an asymmetric key, which other applications validate with only the public key.
/// </summary>
internal sealed class AccessTokenIssuer : IAccessTokenIssuer
{
    /// <summary>
    /// Token type defined by RFC 9068, which distinguishes access tokens from other JWTs.
    /// </summary>
    public const string TokenType = "at+jwt";

    private readonly SigningCertificateProvider _certificateProvider;
    private readonly JwtSettings _settings;
    private readonly TimeProvider _timeProvider;

    public AccessTokenIssuer(
        [FromKeyedServices(JwtSettings.SectionName)] SigningCertificateProvider certificateProvider,
        IOptions<JwtSettings> options,
        TimeProvider timeProvider)
    {
        _certificateProvider = certificateProvider;
        _settings = options.Value;
        _timeProvider = timeProvider;
    }

    public Result<IssuedToken> Issue(AuthenticatedMember member, string sessionId)
    {
        var getCertificateResult = _certificateProvider.GetCertificate();

        if (getCertificateResult.IsFailed)
            return getCertificateResult.ToResult();

        var issuedAt = _timeProvider.GetUtcNow();

        var descriptor = new SecurityTokenDescriptor
        {
            TokenType = TokenType,
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            IssuedAt = issuedAt.UtcDateTime,
            NotBefore = issuedAt.UtcDateTime,
            Expires = issuedAt.AddSeconds(_settings.LifetimeSeconds).UtcDateTime,
            // The token is not encrypted: do not add personal data here.
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = member.MemberId,
                [JwtRegisteredClaimNames.Sid] = sessionId,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
            },
            SigningCredentials = new SigningCredentials(
                new X509SecurityKey(getCertificateResult.Value),
                SecurityAlgorithms.RsaSha256)
        };

        return new IssuedToken(
            new JsonWebTokenHandler().CreateToken(descriptor),
            issuedAt,
            _settings.LifetimeSeconds);
    }
}
