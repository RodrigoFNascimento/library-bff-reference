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
    /// Programmable failures of the simulated APIs.
    /// </summary>
    public FailureSimulator Failures => _simulator.Services.GetRequiredService<FailureSimulator>();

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
    public HttpClient CreateAppClient()
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("Client-Platform", "Android");
        client.DefaultRequestHeaders.Add("Client-Version", "2.1.0");

        return client;
    }

    /// <summary>
    /// Creates an authenticated client.
    /// </summary>
    /// <param name="username">Simulated API user.</param>
    /// <returns>The HTTP client.</returns>
    public async Task<HttpClient> CreateMemberClientAsync(string username)
    {
        var client = CreateAppClient();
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

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var simulatorUrl = _simulator.Urls.Single();

        builder
            .UseEnvironment("Development")
            .UseSetting("ApplicationCredentials:Password", LibraryData.ClientSecret)
            .UseSetting("Sso:EbookPartner:PseudonymKey", "integration-tests")
            .UseSetting("ExternalApis:Defaults:Resilience:Retry:Delay", "00:00:00.010")
            .UseSetting("ExternalApis:AppManagement:Url", $"{simulatorUrl}/app-management/")
            .UseSetting("ExternalApis:Branches:Url", $"{simulatorUrl}/branches/")
            .UseSetting("ExternalApis:Circulation:Url", $"{simulatorUrl}/circulation/")
            .UseSetting("ExternalApis:DigitalLibrary:Url", $"{simulatorUrl}/digital-library/")
            .UseSetting("ExternalApis:Fines:Url", $"{simulatorUrl}/fines/")
            .UseSetting("ExternalApis:Identity:Url", $"{simulatorUrl}/identity/")
            .UseSetting("ExternalApis:Members:Url", $"{simulatorUrl}/members/")
            .UseSetting("ExternalApis:Pins:Url", $"{simulatorUrl}/pin/");
    }
}
