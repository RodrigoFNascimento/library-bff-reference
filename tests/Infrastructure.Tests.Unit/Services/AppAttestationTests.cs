using Application.Reasons;
using Application.Reasons.Security;
using FluentResults;
using Infrastructure.HealthChecks;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;
using System.Net;
using System.Security.Cryptography;

namespace Infrastructure.Tests.Unit.Services;

public sealed class AppAttestationTests : IDisposable
{
    private const string AppId = "app-android";
    private const string Audience = "audience";
    private const string Issuer = "issuer";

    private readonly IFeatureManager _featureManager = Substitute.For<IFeatureManager>();
    private readonly RSA _otherRsa = RSA.Create(keySizeInBits: 2048);
    private readonly RSA _rsa = RSA.Create(keySizeInBits: 2048);

    public AppAttestationTests() =>
        _featureManager
            .IsEnabledAsync(FeatureFlags.AppAttestation, Arg.Any<CancellationToken>())
            .Returns(true);

    public void Dispose()
    {
        _rsa.Dispose();
        _otherRsa.Dispose();
    }

    [Theory]
    [InlineData(AppId)]
    [InlineData("app-ios")]
    public async Task ValidateAsync_WhenTokenIsValid_ShouldSucceed(string appId)
    {
        // Act
        var result = await ValidateAsync(CreateToken(appId: appId));

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task ValidateAsync_WhenFlagIsDisabled_ShouldNotRequireTokenOrKeys()
    {
        // Arrange
        _featureManager
            .IsEnabledAsync(FeatureFlags.AppAttestation, Arg.Any<CancellationToken>())
            .Returns(false);
        var (keyManager, handler) = CreateKeyManager(_ => CreateKeysResponse("key-1", _rsa));

        // Act
        var result = await ValidateAsync(attestationToken: string.Empty, keyManager);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ValidateAsync_WhenTokenIsMissing_ShouldNameHeader(string attestationToken)
    {
        // Act
        var result = await ValidateAsync(attestationToken);

        // Assert
        var error = Assert.IsType<ValidationError>(Assert.Single(result.Errors));
        Assert.Equal(
            "The 'Client-Attestation' header is required.",
            Assert.Single(error.Errors["Client-Attestation"]));
    }

    [Fact]
    public async Task ValidateAsync_WhenTokenIsNotTrusted_ShouldFail()
    {
        // Arrange
        Dictionary<string, string> tokens = new()
        {
            ["malformed"] = "malformed",
            ["issuer"] = CreateToken(issuer: "other"),
            ["audience"] = CreateToken(audience: "other"),
            ["type"] = CreateToken(type: "at+jwt"),
            ["expired"] = CreateToken(expiresIn: TimeSpan.FromMinutes(-1)),
            ["signature"] = CreateToken(rsa: _otherRsa),
            ["algorithm"] = CreateToken(algorithm: SecurityAlgorithms.RsaSha512),
            ["app"] = CreateToken(appId: "another-app")
        };

        foreach (var (scenario, token) in tokens)
        {
            // Act
            var result = await ValidateAsync(token);

            // Assert
            Assert.True(result.IsFailed, scenario);
            var error = Assert.IsType<SecurityError>(Assert.Single(result.Errors));
            Assert.Equal(SecurityFailures.InvalidAppAttestation, error.FailureCode);
            Assert.Equal("The app could not be verified.", error.Message);
            Assert.False(string.IsNullOrEmpty(Assert.Single(error.Reasons).Message), scenario);
        }
    }

    [Fact]
    public async Task ValidateAsync_WhenKeysAreInMemory_ShouldNotDownloadThemAgain()
    {
        // Arrange
        var (keyManager, handler) = CreateKeyManager(_ => CreateKeysResponse("key-1", _rsa));

        // Act
        await ValidateAsync(CreateToken(), keyManager);
        var result = await ValidateAsync(CreateToken(), keyManager);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task ValidateAsync_WhenProviderReplacesKey_ShouldDownloadNewOne()
    {
        // Arrange
        var (keyManager, _) = CreateKeyManager(request => request == 1
            ? CreateKeysResponse("key-1", _rsa)
            : CreateKeysResponse("key-2", _otherRsa));
        await ValidateAsync(CreateToken(), keyManager);

        var token = CreateToken(rsa: _otherRsa, keyId: "key-2");

        // Act
        var result = await ValidateAsync(token, keyManager);

        // The new keys are downloaded in the background, after the first rejection.
        for (var attempt = 0; result.IsFailed && attempt < 100; attempt++)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(50), TestContext.Current.CancellationToken);
            result = await ValidateAsync(token, keyManager);
        }

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "")]
    [InlineData(HttpStatusCode.OK, "not-json")]
    [InlineData(HttpStatusCode.OK, """{"keys":[]}""")]
    public async Task ValidateAsync_WhenKeysAreUnavailable_ShouldNotBlameToken(
        HttpStatusCode statusCode,
        string content)
    {
        // Arrange
        var (keyManager, _) = CreateKeyManager(_ => StubHttpMessageHandler.Json(statusCode, content));

        // Act
        var result = await ValidateAsync(CreateToken(), keyManager);

        // Assert
        var error = Assert.Single(result.Errors);
        Assert.IsType<Error>(error);
        Assert.IsType<ExceptionalError>(Assert.Single(error.Reasons));
        Assert.Equal(HealthStatus.Degraded, await CheckHealthAsync(keyManager));
    }

    [Fact]
    public async Task CheckHealthAsync_WhenKeysAreAvailable_ShouldBeHealthy()
    {
        // Arrange
        var (keyManager, _) = CreateKeyManager(_ => CreateKeysResponse("key-1", _rsa));

        // Act
        var status = await CheckHealthAsync(keyManager);

        // Assert
        Assert.Equal(HealthStatus.Healthy, status);
    }

    private static async Task<HealthStatus> CheckHealthAsync(BaseConfigurationManager keyManager)
    {
        var healthCheckResult = await new AppAttestationHealthCheck(keyManager).CheckHealthAsync(
            new HealthCheckContext(),
            TestContext.Current.CancellationToken);

        return healthCheckResult.Status;
    }

    private static (BaseConfigurationManager KeyManager, StubHttpMessageHandler Handler) CreateKeyManager(
        Func<int, HttpResponseMessage> createResponse)
    {
        var handler = new StubHttpMessageHandler(createResponse);
        var keyManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            "https://provider.example/jwks",
            new AppAttestationKeysRetriever(),
            new HttpDocumentRetriever(new HttpClient(handler)));

        return (keyManager, handler);
    }

    private static HttpResponseMessage CreateKeysResponse(string keyId, RSA rsa)
    {
        var parameters = rsa.ExportParameters(includePrivateParameters: false);
        var modulus = Base64UrlEncoder.Encode(parameters.Modulus);
        var exponent = Base64UrlEncoder.Encode(parameters.Exponent);

        return StubHttpMessageHandler.Json(
            HttpStatusCode.OK,
            $$"""{"keys":[{"kty":"RSA","use":"sig","kid":"{{keyId}}","n":"{{modulus}}","e":"{{exponent}}"}]}""");
    }

    private Task<Result> ValidateAsync(string attestationToken, BaseConfigurationManager? keyManager = null) =>
        new AppAttestationService(
            _featureManager,
            keyManager ?? CreateKeyManager(_ => CreateKeysResponse("key-1", _rsa)).KeyManager,
            Options.Create(new AppAttestationSettings
            {
                Issuer = Issuer,
                Audience = Audience,
                AppIds = [AppId, "app-ios"]
            })).ValidateAsync(attestationToken, TestContext.Current.CancellationToken);

    private string CreateToken(
        string appId = AppId,
        string issuer = Issuer,
        string audience = Audience,
        string type = "JWT",
        string algorithm = SecurityAlgorithms.RsaSha256,
        string keyId = "key-1",
        TimeSpan? expiresIn = null,
        RSA? rsa = null)
    {
        // The library validates the lifetime with the system clock.
        var expires = TimeProvider.System.GetUtcNow().Add(expiresIn ?? TimeSpan.FromHours(1)).UtcDateTime;

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            TokenType = type,
            Issuer = issuer,
            Audience = audience,
            IssuedAt = expires.AddHours(-1),
            NotBefore = expires.AddHours(-1),
            Expires = expires,
            Claims = new Dictionary<string, object> { [JwtRegisteredClaimNames.Sub] = appId },
            SigningCredentials = new SigningCredentials(
                new RsaSecurityKey(rsa ?? _rsa) { KeyId = keyId },
                algorithm)
            {
                CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = false }
            }
        });
    }
}
