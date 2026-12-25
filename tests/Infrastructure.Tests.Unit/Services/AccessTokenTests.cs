using Application.Models.Identity;
using FluentResults;
using Infrastructure.HealthChecks;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Tests.Unit.Services;

public sealed class AccessTokenTests : IDisposable
{
    private const string SessionId = "session-1";

    private static readonly AuthenticatedMember _member = new("1001", "Ana");

    private static readonly DateTimeOffset _now = new(
        new DateOnly(year: 2026, month: 3, day: 10),
        new TimeOnly(12, 0),
        TimeSpan.Zero);

    private readonly SigningCertificateProvider _certificateProvider;
    private readonly AccessTokenIssuer _issuer;
    private readonly FakeTimeProvider _timeProvider = new(_now);

    public AccessTokenTests()
    {
        _certificateProvider = new SigningCertificateProvider(
            new CertificateSettings { UseEphemeral = true },
            _timeProvider);
        _issuer = new AccessTokenIssuer(
            _certificateProvider,
            Options.Create(new JwtSettings { Issuer = "issuer", Audience = "audience", LifetimeSeconds = 60 }),
            _timeProvider);
    }

    public void Dispose() => _certificateProvider.Dispose();

    [Fact]
    public async Task Issue_WhenMemberIsAuthenticated_ShouldBeVerifiableWithPublishedKey()
    {
        // Arrange
        var publicKey = Assert.Single(GetPublicKeys().Value);

        // Act
        var token = _issuer.Issue(_member, SessionId).Value;

        // Assert
        var validation = await new JsonWebTokenHandler().ValidateTokenAsync(
            token.Value,
            new TokenValidationParameters
            {
                ValidIssuer = "issuer",
                ValidAudience = "audience",
                ValidAlgorithms = [publicKey.Algorithm],
                ValidTypes = ["at+jwt"],
                ValidateLifetime = false,
                IssuerSigningKey = new JsonWebKey
                {
                    Kty = "RSA",
                    Kid = publicKey.KeyId,
                    N = publicKey.Modulus,
                    E = publicKey.Exponent
                }
            });
        Assert.True(validation.IsValid, validation.Exception?.Message);
        Assert.Equal(publicKey.KeyId, Assert.IsType<JsonWebToken>(validation.SecurityToken).Kid);
        Assert.Equal("RS256", publicKey.Algorithm);
        Assert.Equal("1001", validation.Claims["sub"]);
        Assert.Equal(_now.AddSeconds(60).UtcDateTime, validation.SecurityToken.ValidTo);
        Assert.Equal(_now, token.IssuedAt);
        Assert.Equal(60, token.ExpiresInSeconds);
    }

    [Fact]
    public void Issue_WhenTokenIsReadable_ShouldContainOnlyIdentifiers()
    {
        // Act
        var token = new JsonWebToken(_issuer.Issue(_member, SessionId).Value.Value);

        // Assert
        Assert.Equal(
            ["aud", "exp", "iat", "iss", "jti", "nbf", "sid", "sub"],
            token.Claims.Select(claim => claim.Type).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Issue_WhenSessionIsRenewed_ShouldKeepSessionAndChangeTokenId()
    {
        // Act
        var first = new JsonWebToken(_issuer.Issue(_member, SessionId).Value.Value);
        var second = new JsonWebToken(_issuer.Issue(_member, SessionId).Value.Value);

        // Assert
        Assert.Equal(SessionId, first.GetClaim("sid").Value);
        Assert.Equal(SessionId, second.GetClaim("sid").Value);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task Certificate_WhenItExpires_ShouldFailWithoutThrowing()
    {
        // Arrange
        var healthCheck = new AccessTokenCertificateHealthCheck(_certificateProvider);
        var before = await healthCheck.CheckHealthAsync(
            new HealthCheckContext(),
            TestContext.Current.CancellationToken);

        // Act
        _timeProvider.Advance(TimeSpan.FromDays(31));

        // Assert
        var after = await healthCheck.CheckHealthAsync(
            new HealthCheckContext(),
            TestContext.Current.CancellationToken);
        Assert.Equal(HealthStatus.Healthy, before.Status);
        Assert.Equal(HealthStatus.Degraded, after.Status);
        Assert.True(_issuer.Issue(_member, SessionId).IsFailed);
        Assert.True(GetPublicKeys().IsFailed);
    }

    private Result<IReadOnlyList<PublicSigningKey>> GetPublicKeys()
    {
        using var keyRing = new AccessTokenKeyRing(_certificateProvider, Options.Create(new JwtSettings()));

        return new PublicSigningKeyProvider(keyRing).GetPublicKeys();
    }
}
