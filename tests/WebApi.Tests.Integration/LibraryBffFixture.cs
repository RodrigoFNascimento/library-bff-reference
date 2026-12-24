using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SimulatedApis;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using WebApi.Endpoints.Authentication.V1.Login;
using WebApi.Tests.Integration;

[assembly: AssemblyFixture(typeof(LibraryBffFixture))]

namespace WebApi.Tests.Integration;

/// <summary>
/// Starts the BFF in memory and the simulated APIs on a free port.
/// </summary>
public sealed class LibraryBffFixture : WebApplicationFactory<LoginRequest>, IAsyncLifetime
{
    private readonly WebApplication _simulator = SimulatorApp.Create("--urls=http://127.0.0.1:0");

    /// <summary>
    /// Simulated provider that attests the app.
    /// </summary>
    public AppAttestationIssuer AppAttestation => _simulator.Services.GetRequiredService<AppAttestationIssuer>();

    /// <summary>
    /// Programmable failures of the simulated APIs.
    /// </summary>
    public FailureSimulator Failures => _simulator.Services.GetRequiredService<FailureSimulator>();

    /// <summary>
    /// Base address of the simulated APIs.
    /// </summary>
    public string SimulatorUrl => _simulator.Urls.Single();

    /// <summary>
    /// Application tokens issued by the simulated APIs.
    /// </summary>
    public TokenStore Tokens => _simulator.Services.GetRequiredService<TokenStore>();

    public async ValueTask InitializeAsync() => await _simulator.StartAsync();

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _simulator.DisposeAsync();
    }

    /// <summary>
    /// Creates a client with the app headers but without a token.
    /// </summary>
    /// <returns>The HTTP client.</returns>
    public HttpClient CreateAppClient() => AddAppHeaders(CreateClient());

    /// <summary>
    /// Creates an authenticated client.
    /// </summary>
    /// <param name="username">Simulated API user.</param>
    /// <param name="disabledFeature">
    /// Feature flag to disable, in a separate instance of the BFF; <see langword="null"/> to use the shared one.
    /// </param>
    /// <returns>The HTTP client.</returns>
    public Task<HttpClient> CreateMemberClientAsync(string username, string? disabledFeature = null) =>
        disabledFeature is null
            ? LogInAsync(CreateAppClient(), username)
            : CreateMemberClientAsync(
                username,
                builder => builder.UseSetting($"FeatureManagement:{disabledFeature}", "false"));

    /// <summary>
    /// Creates an authenticated client for a separate instance of the BFF.
    /// </summary>
    /// <param name="username">Simulated API user.</param>
    /// <param name="configure">Changes the configuration or the services of the separate instance.</param>
    /// <returns>The HTTP client.</returns>
    public Task<HttpClient> CreateMemberClientAsync(string username, Action<IWebHostBuilder> configure)
    {
        // The fixture disposes the factories created from it.
        var client = WithWebHostBuilder(configure).CreateClient();

        return LogInAsync(AddAppHeaders(client), username);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder
            .UseEnvironment("Development")
            .UseSetting("AppAttestation:JwksUrl", $"{SimulatorUrl}/app-attestation/jwks")
            .UseSetting("ApplicationCredentials:Password", LibraryData.ClientSecret)
            .UseSetting("Sso:EbookPartner:PseudonymKey", "integration-tests")
            .UseSetting("ExternalApis:Defaults:Resilience:Retry:Delay", "00:00:00.010")
            .UseSetting("ExternalApis:AppManagement:Url", $"{SimulatorUrl}/app-management/")
            .UseSetting("ExternalApis:Branches:Url", $"{SimulatorUrl}/branches/")
            .UseSetting("ExternalApis:Circulation:Url", $"{SimulatorUrl}/circulation/")
            .UseSetting("ExternalApis:DigitalLibrary:Url", $"{SimulatorUrl}/digital-library/")
            .UseSetting("ExternalApis:Fines:Url", $"{SimulatorUrl}/fines/")
            .UseSetting("ExternalApis:Identity:Url", $"{SimulatorUrl}/identity/")
            .UseSetting("ExternalApis:Members:Url", $"{SimulatorUrl}/members/")
            .UseSetting("ExternalApis:Pins:Url", $"{SimulatorUrl}/pin/");
    }

    private HttpClient AddAppHeaders(HttpClient client)
    {
        client.DefaultRequestHeaders.Add("Client-Attestation", AppAttestation.Issue("library-app-android"));
        client.DefaultRequestHeaders.Add("Client-Platform", "Android");
        client.DefaultRequestHeaders.Add("Client-Version", "2.1.0");

        return client;
    }

    private async Task<HttpClient> LogInAsync(HttpClient client, string username)
    {
        var member = _simulator.Services
            .GetRequiredService<LibraryData>()
            .Members
            .Single(member => member.Username == username);
        var response = await client.PostAsJsonAsync(
            "/v1/authentication/login",
            new { username, password = member.Password },
            TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            body.GetProperty("access_token").GetString());

        return client;
    }
}
