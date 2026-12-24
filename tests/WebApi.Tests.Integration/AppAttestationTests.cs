using Infrastructure.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace WebApi.Tests.Integration;

/// <summary>
/// Exercises the operations that only the genuine app can request.
/// </summary>
public sealed class AppAttestationTests
{
    private const string LoginPath = "/v1/authentication/login";
    private const string RefreshPath = "/v1/authentication/refresh";

    private readonly LibraryBffFixture _fixture;

    public AppAttestationTests(LibraryBffFixture fixture) => _fixture = fixture;

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(LoginPath)]
    [InlineData(RefreshPath)]
    public async Task Request_WhenAttestationIsMissing_ShouldReturn400(string path)
    {
        // Arrange
        var client = CreateClient(attestationToken: null);

        // Act
        var response = await PostAsync(client, path);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadAsync(response)).GetProperty("errors").TryGetProperty("Client-Attestation", out _));
    }

    [Theory]
    [InlineData(LoginPath)]
    [InlineData(RefreshPath)]
    public async Task Request_WhenAttestationBelongsToAnotherApp_ShouldReturn403(string path)
    {
        // Arrange
        var client = CreateClient(_fixture.AppAttestation.Issue("another-app"));

        // Act
        var response = await PostAsync(client, path);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("security.invalid_app_attestation", (await ReadAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Refresh_WhenAttestationIsRejected_ShouldNotUseRefreshToken()
    {
        // Arrange
        var client = _fixture.CreateAppClient();
        var login = await ReadAsync(await PostAsync(client, LoginPath));
        var body = new { refresh_token = login.GetProperty("refresh_token").GetString() };
        await CreateClient("invalid").PostAsJsonAsync(RefreshPath, body, CancellationToken);

        // Act
        var response = await client.PostAsJsonAsync(RefreshPath, body, CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Logout_WhenAttestationIsMissing_ShouldReturn204()
    {
        // Act
        var response = await PostAsync(CreateClient(attestationToken: null), "/v1/authentication/logout");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Login_WhenFeatureIsDisabled_ShouldNotRequireAttestation()
    {
        // Arrange
        using var factory = _fixture.WithWebHostBuilder(builder =>
            builder.UseSetting($"FeatureManagement:{FeatureFlags.AppAttestation}", "false"));
        var client = AddVersionHeaders(factory.CreateClient());

        // Act
        var response = await PostAsync(client, LoginPath);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_WhenProviderKeysAreUnavailable_ShouldReturn500AndDegradeHealth()
    {
        // Arrange
        using var factory = _fixture.WithWebHostBuilder(builder =>
            builder.UseSetting("AppAttestation:JwksUrl", $"{_fixture.SimulatorUrl}/app-attestation/unknown"));
        var client = AddVersionHeaders(factory.CreateClient());
        client.DefaultRequestHeaders.Add("Client-Attestation", _fixture.AppAttestation.Issue("library-app-android"));

        // Act
        var response = await PostAsync(client, LoginPath);
        var health = await client.GetAsync("/health", CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal("Degraded", await health.Content.ReadAsStringAsync(CancellationToken));
    }

    [Fact]
    public void Startup_WhenAudienceIsMissing_ShouldFail()
    {
        // Arrange
        using var factory = _fixture.WithWebHostBuilder(builder =>
            builder.UseSetting("AppAttestation:Audience", ""));

        // Act
        var exception = Assert.Throws<OptionsValidationException>(factory.CreateClient);

        // Assert
        Assert.Contains("Audience", exception.Message);
    }

    private static HttpClient AddVersionHeaders(HttpClient client)
    {
        client.DefaultRequestHeaders.Add("Client-Platform", "Android");
        client.DefaultRequestHeaders.Add("Client-Version", "2.1.0");

        return client;
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string path) =>
        client.PostAsJsonAsync(
            path,
            new { username = "ana", password = "reading123", refresh_token = "unknown" },
            CancellationToken);

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken);

    private HttpClient CreateClient(string? attestationToken)
    {
        var client = AddVersionHeaders(_fixture.CreateClient());

        if (attestationToken is not null)
            client.DefaultRequestHeaders.Add("Client-Attestation", attestationToken);

        return client;
    }
}
