using Application.Services.SpanEnricher;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;

namespace Infrastructure.Tests.Unit.Services;

public sealed class TokenIssuersTests
{
    private static readonly DateTimeOffset _now = new(
        new DateOnly(year: 2026, month: 3, day: 10),
        new TimeOnly(12, 0),
        TimeSpan.Zero);

    private readonly FakeTimeProvider _timeProvider = new(_now);

    [Fact]
    public async Task IssueEbookPartnerToken_WhenCertificateIsValid_ShouldBeVerifiableWithPublicKey()
    {
        // Arrange
        var options = CreateSsoOptions(new CertificateSettings { UseEphemeral = true });
        using var certificateProvider = new SigningCertificateProvider(
            options.Value.SigningCertificate,
            _timeProvider);
        var sut = CreateSsoIssuer(certificateProvider, options);

        // Act
        var result = sut.IssueEbookPartnerToken("pseudonym");

        // Assert
        using var publicKey = certificateProvider.GetCertificate().Value.PublicKey.GetRSAPublicKey();
        var validation = await new JsonWebTokenHandler().ValidateTokenAsync(
            result.Value.Value,
            new TokenValidationParameters
            {
                ValidIssuer = "issuer",
                ValidAudience = "partner",
                ValidateLifetime = false,
                IssuerSigningKey = new RsaSecurityKey(publicKey)
            });
        Assert.True(validation.IsValid, validation.Exception?.Message);
        Assert.Equal("pseudonym", validation.Claims["sub"]);
        Assert.Equal("app", validation.Claims["azp"]);
    }

    [Theory]
    [InlineData("missing.pfx")]
    [InlineData("missing.pem")]
    [InlineData("")]
    public void CheckHealth_WhenCertificateCannotBeRead_ShouldFail(string filePath)
    {
        // Arrange
        var options = CreateSsoOptions(new CertificateSettings { FilePath = filePath });
        using var certificateProvider = new SigningCertificateProvider(
            options.Value.SigningCertificate,
            _timeProvider);

        // Act
        var result = CreateSsoIssuer(certificateProvider, options).CheckHealth();

        // Assert
        Assert.True(result.IsFailed);
    }

    [Fact]
    public void CheckHealth_WhenAccessToCertificateIsDenied_ShouldFail()
    {
        // Arrange
        // Opening a directory as a file is denied on every operating system, regardless of the user.
        var directory = Directory.CreateTempSubdirectory();
        var certificatePath = directory.CreateSubdirectory("certificate.pem").FullName;
        var options = CreateSsoOptions(new CertificateSettings { FilePath = certificatePath });
        using var certificateProvider = new SigningCertificateProvider(
            options.Value.SigningCertificate,
            _timeProvider);

        try
        {
            // Act
            var result = CreateSsoIssuer(certificateProvider, options).CheckHealth();

            // Assert
            Assert.True(result.IsFailed);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void CheckHealth_WhenCertificateExpires_ShouldFail()
    {
        // Arrange
        var options = CreateSsoOptions(new CertificateSettings { UseEphemeral = true });
        using var certificateProvider = new SigningCertificateProvider(
            options.Value.SigningCertificate,
            _timeProvider);
        var sut = CreateSsoIssuer(certificateProvider, options);
        Assert.True(sut.CheckHealth().IsSuccess);

        // Act
        _timeProvider.Advance(TimeSpan.FromDays(31));

        // Assert
        Assert.True(sut.CheckHealth().IsFailed);
    }

    private static IOptions<EbookPartnerSettings> CreateSsoOptions(CertificateSettings certificate) =>
        Options.Create(new EbookPartnerSettings
        {
            Issuer = "issuer",
            Audience = "partner",
            AuthorizedParty = "app",
            LifetimeSeconds = 60,
            SigningCertificate = certificate
        });

    private SsoTokenIssuer CreateSsoIssuer(
        SigningCertificateProvider certificateProvider,
        IOptions<EbookPartnerSettings> options) =>
        new(certificateProvider, options, Substitute.For<ISpanEnricher>(), _timeProvider);
}
