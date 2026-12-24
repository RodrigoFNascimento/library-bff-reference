using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace WebApi.Tests.Integration;

/// <summary>
/// Exercises the member login and the token validation by other applications.
/// </summary>
public sealed class AuthenticationTests
{
    private readonly HttpClient _client;

    public AuthenticationTests(LibraryBffFixture fixture) => _client = fixture.CreateAppClient();

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Login_WhenTokenIsValidatedByAnotherApplication_ShouldNeedOnlyTheJwksDocument()
    {
        // Arrange
        var jwks = await _client.GetStringAsync("/.well-known/jwks.json", CancellationToken);

        // Act
        var response = await LoginAsync("ana", "reading123");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var validation = await new JsonWebTokenHandler().ValidateTokenAsync(
            (await ReadAsync(response)).GetProperty("access_token").GetString(),
            new TokenValidationParameters
            {
                ValidIssuer = "library-bff",
                ValidAudience = "library-bff",
                ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
                ValidTypes = ["at+jwt"],
                IssuerSigningKeys = new JsonWebKeySet(jwks).GetSigningKeys()
            });
        Assert.True(validation.IsValid, validation.Exception?.Message);
        Assert.Equal("1001", validation.Claims["sub"]);
    }

    [Fact]
    public async Task Login_WhenPasswordIsWrong_ShouldReturn401WithCode()
    {
        // Act
        var response = await LoginAsync("ana", "wrong");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("security.invalid_credentials", (await ReadAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Login_WhenBodyIsIncomplete_ShouldReturn400()
    {
        // Act
        var response = await LoginAsync(username: "", password: "");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var messages = (await ReadAsync(response))
            .GetProperty("errors")
            .EnumerateObject()
            .Select(error => error.Value[0].GetString());
        Assert.Contains("The 'username' field is required.", messages);
    }

    [Fact]
    public async Task Login_WhenAppIsOutdated_ShouldReturn426()
    {
        // Arrange
        _client.DefaultRequestHeaders.Remove("Client-Version");
        _client.DefaultRequestHeaders.Add("Client-Version", "2.0.9");

        // Act
        var response = await LoginAsync("ana", "any");

        // Assert
        Assert.Equal(HttpStatusCode.UpgradeRequired, response.StatusCode);
        Assert.Equal("2.1.0", response.Headers.GetValues("Minimum-Version").Single());
    }

    [Fact]
    public async Task Refresh_WhenTokenIsValid_ShouldRenewSameSession()
    {
        // Arrange
        var login = await ReadAsync(await LoginAsync("ana", "reading123"));

        // Act
        var response = await PostTokenAsync("refresh", GetRefreshToken(login));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var refresh = await ReadAsync(response);
        Assert.NotEqual(GetRefreshToken(login), GetRefreshToken(refresh));
        Assert.Equal(ReadClaim(login, "sub"), ReadClaim(refresh, "sub"));
        Assert.Equal(ReadClaim(login, "sid"), ReadClaim(refresh, "sid"));
        SetToken(refresh);
        var home = await _client.GetAsync("/v1/home/physical", CancellationToken);
        Assert.Equal(HttpStatusCode.OK, home.StatusCode);
    }

    [Fact]
    public async Task Refresh_WhenTokenIsReused_ShouldRevokeSession()
    {
        // Arrange
        var login = await ReadAsync(await LoginAsync("ana", "reading123"));
        var refresh = await ReadAsync(await PostTokenAsync("refresh", GetRefreshToken(login)));

        // Act
        var reuseResponse = await PostTokenAsync("refresh", GetRefreshToken(login));

        // Assert
        var latestTokenResponse = await PostTokenAsync("refresh", GetRefreshToken(refresh));
        await AssertSessionEndedAsync(reuseResponse);
        await AssertSessionEndedAsync(latestTokenResponse);
    }

    [Fact]
    public async Task Refresh_WhenTokenIsMissing_ShouldReturn400()
    {
        // Act
        var response = await PostTokenAsync("refresh", refreshToken: "");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Logout_WhenSessionIsActive_ShouldPreventRefresh()
    {
        // Arrange
        var login = await ReadAsync(await LoginAsync("ana", "reading123"));

        // Act
        var response = await PostTokenAsync("logout", GetRefreshToken(login));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await AssertSessionEndedAsync(await PostTokenAsync("refresh", GetRefreshToken(login)));
    }

    [Fact]
    public async Task Logout_WhenTokenIsUnknown_ShouldReturn204()
    {
        // Act
        var response = await PostTokenAsync("logout", "unknown");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task GetJwks_WhenRequested_ShouldContainOnlyPublicParameters()
    {
        // Act
        var jwks = await ReadAsync(await _client.GetAsync("/.well-known/jwks.json", CancellationToken));

        // Assert
        var key = Assert.Single(jwks.GetProperty("keys").EnumerateArray());
        Assert.Equal(
            ["kty", "use", "kid", "alg", "n", "e"],
            key.EnumerateObject().Select(property => property.Name));
    }

    [Fact]
    public async Task ProtectedEndpoint_WhenSsoTokenIsSent_ShouldReturn401()
    {
        // Arrange
        var login = await ReadAsync(await LoginAsync("ana", "reading123"));
        SetToken(login);
        var sso = await ReadAsync(await _client.PostAsync(
            "/v1/sso/ebook-partner/token",
            content: null,
            CancellationToken));
        SetToken(sso);

        // Act
        var response = await _client.GetAsync("/v1/home/physical", CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken);

    private static async Task AssertSessionEndedAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("security.invalid_refresh_token", (await ReadAsync(response)).GetProperty("code").GetString());
    }

    private static string GetRefreshToken(JsonElement body) => body.GetProperty("refresh_token").GetString()!;

    private static string ReadClaim(JsonElement body, string type) =>
        new JsonWebToken(body.GetProperty("access_token").GetString()).GetClaim(type).Value;

    private Task<HttpResponseMessage> PostTokenAsync(string operation, string refreshToken) =>
        _client.PostAsJsonAsync(
            $"/v1/authentication/{operation}",
            new { refresh_token = refreshToken },
            CancellationToken);

    private void SetToken(JsonElement body) =>
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            body.GetProperty("access_token").GetString());

    private Task<HttpResponseMessage> LoginAsync(string username, string password) =>
        _client.PostAsJsonAsync("/v1/authentication/login", new { username, password }, CancellationToken);
}
