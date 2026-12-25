using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using SimulatedApis;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace WebApi.Tests.Integration;

/// <summary>
/// Exercises the app flows through the public HTTP contract.
/// </summary>
public sealed class EndpointsTests
{
    private readonly LibraryBffFixture _fixture;

    public EndpointsTests(LibraryBffFixture fixture) => _fixture = fixture;

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("GET", "/v1/home/physical")]
    [InlineData("GET", "/v1/home/digital")]
    [InlineData("GET", "/v1/branches/downtown/opening-hours")]
    [InlineData("POST", "/v1/loans/checkouts")]
    [InlineData("GET", "/v1/loans/checkouts/1")]
    [InlineData("POST", "/v1/loans/checkouts/1/confirmation")]
    [InlineData("POST", "/v1/loans/loan-1/renewal")]
    [InlineData("POST", "/v1/sso/ebook-partner/token")]
    public async Task ProtectedEndpoint_WhenTokenIsMissing_ShouldReturn401(string method, string path)
    {
        // Arrange
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        if (method == "POST")
            request.Content = JsonContent.Create(new { });

        // Act
        var response = await _fixture.CreateAppClient().SendAsync(request, CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public void Endpoint_WhenNotListedAsPublic_ShouldRequireToken()
    {
        // Act
        var publicRoutes = _fixture.Services
            .GetRequiredService<EndpointDataSource>()
            .Endpoints
            .OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Select(endpoint => $"/{endpoint.RoutePattern.RawText?.TrimStart('/')}")
            .Where(route => !route.StartsWith("/swagger", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal);

        // Assert
        Assert.Equal(
            [
                "/.well-known/jwks.json",
                "/alive",
                "/health",
                "/openapi/{documentName}.json",
                "/v{version:apiVersion}/authentication/login",
                "/v{version:apiVersion}/authentication/logout",
                "/v{version:apiVersion}/authentication/refresh"
            ],
            publicRoutes);
    }

    [Fact]
    public async Task Endpoint_WhenItDoesNotDefineAPolicy_ShouldRequireToken()
    {
        // Act
        var policy = await _fixture.Services
            .GetRequiredService<IAuthorizationPolicyProvider>()
            .GetFallbackPolicyAsync();
        var response = await _fixture.CreateClient().GetAsync("/unknown", CancellationToken);

        // Assert
        Assert.NotNull(policy);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/v1/authentication/login", false)]
    [InlineData("/v1/loans/checkouts", true)]
    public async Task OpenApi_WhenEndpointIsNotPublic_ShouldDocumentTheToken(string path, bool requiresToken)
    {
        // Act
        var document = await ReadAsync(await _fixture.CreateClient().GetAsync("/openapi/v1.json", CancellationToken));

        // Assert
        var operation = document
            .GetProperty("paths")
            .GetProperty(path)
            .GetProperty("post");
        Assert.Equal(requiresToken, operation.TryGetProperty("security", out _));
    }

    [Fact]
    public async Task GetPhysicalHome_WhenSourcesRespond_ShouldAggregateThem()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var home = await ReadAsync(await client.GetAsync("/v1/home/physical", CancellationToken));

        // Assert
        Assert.Equal("LIB-000102", home.GetProperty("cardNumber").GetString());
        Assert.Equal(4.50m, home.GetProperty("pendingFinesAmount").GetDecimal());
        Assert.True(home.GetProperty("loans")[0].GetProperty("overdue").GetBoolean());
        Assert.Equal(2, home.GetProperty("holds").GetArrayLength());
        Assert.Empty(home.GetProperty("unavailableSections").EnumerateArray());
    }

    [Fact]
    public async Task GetDigitalHome_WhenLoanHasExpired_ShouldReturnOnlyActiveOne()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var home = await ReadAsync(await client.GetAsync("/v1/home/digital", CancellationToken));

        // Assert
        Assert.Equal("EPUB", Assert.Single(home.GetProperty("loans").EnumerateArray()).GetProperty("format").GetString());
    }

    [Fact]
    public async Task GetPhysicalHome_WhenHoldsAreUnavailable_ShouldInformSection()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("bruno");
        _fixture.Failures.Schedule("/1002/holds", statusCode: 503, count: 100);

        // Act
        var response = await client.GetAsync("/v1/home/physical", CancellationToken);
        _fixture.Failures.Clear();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var home = await ReadAsync(response);
        Assert.Equal("holds", Assert.Single(home.GetProperty("unavailableSections").EnumerateArray()).GetString());
    }

    [Fact]
    public async Task GetPhysicalHome_WhenApplicationTokenIsRevoked_ShouldRenewIt()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");
        _fixture.Tokens.RevokeAll();

        // Act
        var response = await client.GetAsync("/v1/home/physical", CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetPhysicalHome_WhenNoCardIsActive_ShouldReturn404()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("carla");

        // Act
        var response = await client.GetAsync("/v1/home/physical", CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Checkout_WhenPinIsRequired_ShouldCompleteWholeFlow()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("bruno");

        // Act
        var checkoutUri = await CreateCheckoutAsync(client, "rare-book");
        var pending = await ReadAsync(await client.GetAsync(checkoutUri, CancellationToken));
        var wrongPin = await SendPinAsync(client, $"{checkoutUri}/confirmation", "0000");
        var confirmation = await SendPinAsync(client, $"{checkoutUri}/confirmation", "4321");
        var approved = await ReadAsync(await client.GetAsync(checkoutUri, CancellationToken));

        // Assert
        Assert.Equal("pin-required", pending.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongPin.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, confirmation.StatusCode);
        Assert.Equal("approved", approved.GetProperty("status").GetString());
    }

    [Theory]
    [InlineData("common-book", "approved")]
    [InlineData("rare-book", "pin-required")]
    [InlineData("reference-work", "denied")]
    public async Task CreateCheckout_WhenBookIsRequested_ShouldReturnStatus(string bookId, string expectedStatus)
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("bruno");

        // Act
        var response = await SendCheckoutAsync(client, bookId);

        // Assert
        Assert.Equal(expectedStatus, (await ReadAsync(response)).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Checkout_WhenItBelongsToAnotherMember_ShouldReturn404()
    {
        // Arrange
        var checkoutUri = await CreateCheckoutAsync(
            await _fixture.CreateMemberClientAsync("bruno"),
            "rare-book");
        var otherMember = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var response = await otherMember.GetAsync(checkoutUri, CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetCheckout_WhenIdentifierIsTheHealthPath_ShouldReturn404()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var response = await client.GetAsync("/v1/loans/checkouts/health", CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RenewLoan_WhenAllowed_ShouldRenewOnlyOnce()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var renewed = await SendRenewalAsync(client, "loan-1", LibraryData.Today.AddDays(5));
        var repeated = await SendRenewalAsync(client, "loan-1", LibraryData.Today.AddDays(5));
        var overdue = await SendRenewalAsync(client, "loan-2", LibraryData.Today.AddDays(-6));

        // Assert
        Assert.Equal(HttpStatusCode.OK, renewed.StatusCode);
        var renewal = await ReadAsync(renewed);
        Assert.Equal(1, renewal.GetProperty("remainingRenewals").GetInt32());
        Assert.Equal(renewal.GetRawText(), (await ReadAsync(repeated)).GetRawText());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overdue.StatusCode);
    }

    [Fact]
    public async Task RenewLoan_WhenDueDateIsMissing_ShouldReturn400()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var response = await SendRenewalAsync(client, "loan-3", currentDueDate: null);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadAsync(response)).GetProperty("errors").TryGetProperty("CurrentDueDate", out _));
    }

    [Fact]
    public async Task CreateCheckout_WhenRepeated_ShouldReturnTheSameCheckoutEvenAtTheLimit()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("diego");
        var lastKey = Guid.NewGuid().ToString();

        for (var i = 0; i < LibraryData.MaximumLoans - 1; i++)
            await CreateCheckoutAsync(client, "common-book");

        // Act
        var last = await SendCheckoutAsync(client, "common-book", lastKey);
        var repeated = await SendCheckoutAsync(client, "common-book", lastKey);
        var otherBook = await SendCheckoutAsync(client, "rare-book", lastKey);
        var overLimit = await SendCheckoutAsync(client, "common-book");

        // Assert
        Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        Assert.Equal((await ReadAsync(last)).GetRawText(), (await ReadAsync(repeated)).GetRawText());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherBook.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overLimit.StatusCode);
        Assert.Contains("limit", (await ReadAsync(overLimit)).GetProperty("detail").GetString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("invalid characters!")]
    public async Task CreateCheckout_WhenIdempotencyKeyIsInvalid_ShouldReturn400(string idempotencyKey)
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var response = await SendCheckoutAsync(client, "reference-work", idempotencyKey);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("'Idempotency-Key'", (await ReadAsync(response)).GetProperty("errors").GetRawText());
    }

    [Fact]
    public async Task CreateCheckout_WhenIdempotencyKeyIsMissing_ShouldReturn400()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var response = await client.PostAsJsonAsync(
            "/v1/loans/checkouts",
            new { bookId = "reference-work" },
            CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("'Idempotency-Key'", (await ReadAsync(response)).GetProperty("errors").GetRawText());
    }

    [Fact]
    public async Task ConfirmCheckout_WhenPinIsWrongTooManyTimes_ShouldReturn429EvenForTheRightPin()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("diego");
        const string Uri = "/v1/loans/checkouts/any/confirmation";

        for (var i = 0; i < PinAttempts.MaximumFailures; i++)
            await SendPinAsync(client, Uri, "0000");

        // Act
        var response = await SendPinAsync(client, Uri, "2468");

        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Equal(
            "security.authentication_temporarily_blocked",
            (await ReadAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task OpenApi_WhenOperationCanBeRepeated_ShouldRequireWhatMakesItSafe()
    {
        // Act
        var document = await ReadAsync(await _fixture.CreateClient().GetAsync("/openapi/v1.json", CancellationToken));

        // Assert
        var key = Assert.Single(
            document
                .GetProperty("paths")
                .GetProperty("/v1/loans/checkouts")
                .GetProperty("post")
                .GetProperty("parameters")
                .EnumerateArray(),
            parameter => parameter.GetProperty("name").GetString() == "Idempotency-Key");
        Assert.True(key.TryGetProperty("required", out var isRequired) && isRequired.GetBoolean());
        Assert.Contains(
            "currentDueDate",
            document
                .GetProperty("components")
                .GetProperty("schemas")
                .GetProperty("RenewLoanRequest")
                .GetProperty("required")
                .EnumerateArray()
                .Select(field => field.GetString()));
    }

    [Fact]
    public async Task IssueSsoToken_WhenAuthenticated_ShouldReturnToken()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana");

        // Act
        var response = await client.PostAsync("/v1/sso/ebook-partner/token", content: null, CancellationToken);

        // Assert
        Assert.Equal(3, (await ReadAsync(response)).GetProperty("access_token").GetString()!.Split('.').Length);
    }

    [Fact]
    public async Task IssueSsoToken_WhenFeatureIsDisabled_ShouldReturn404()
    {
        // Arrange
        var client = await _fixture.CreateMemberClientAsync("ana", disabledFeature: FeatureFlags.EbookPartnerSso);

        // Act
        var response = await client.PostAsync("/v1/sso/ebook-partner/token", content: null, CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.True((await ReadAsync(response)).TryGetProperty("traceId", out _));
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/alive")]
    [InlineData("/.well-known/jwks.json")]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task PublicEndpoint_WhenRequested_ShouldReturn200(string path)
    {
        // Act
        var response = await _fixture.CreateClient().GetAsync(path, CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("post", "/v1/authentication/login")]
    [InlineData("post", "/v1/authentication/refresh")]
    [InlineData("post", "/v1/authentication/logout")]
    [InlineData("post", "/v1/loans/checkouts")]
    [InlineData("get", "/v1/loans/checkouts/{checkoutId}")]
    [InlineData("post", "/v1/loans/checkouts/{checkoutId}/confirmation")]
    [InlineData("post", "/v1/loans/{loanId}/renewal")]
    public async Task OpenApi_WhenEndpointValidatesAppVersion_ShouldDocumentItsFailures(string method, string path)
    {
        // Act
        var document = await ReadAsync(await _fixture.CreateClient().GetAsync("/openapi/v1.json", CancellationToken));

        // Assert
        var responses = document
            .GetProperty("paths")
            .GetProperty(path)
            .GetProperty(method)
            .GetProperty("responses");
        Assert.All(
            ["400", "422", "426"],
            status => Assert.True(responses.TryGetProperty(status, out _), $"{status} is not documented."));
    }

    [Theory]
    [InlineData("/v1/authentication/login", true)]
    [InlineData("/v1/authentication/refresh", true)]
    [InlineData("/v1/authentication/logout", false)]
    public async Task OpenApi_WhenEndpointRequiresAttestation_ShouldDocumentIt(string path, bool isRequired)
    {
        // Act
        var document = await ReadAsync(await _fixture.CreateClient().GetAsync("/openapi/v1.json", CancellationToken));

        // Assert
        var operation = document
            .GetProperty("paths")
            .GetProperty(path)
            .GetProperty("post");
        Assert.Equal(isRequired, operation.GetProperty("responses").TryGetProperty("403", out _));
        Assert.Equal(
            isRequired,
            operation
                .GetProperty("parameters")
                .EnumerateArray()
                .Any(parameter => parameter.GetProperty("name").GetString() == "Client-Attestation"
                    && parameter.GetProperty("required").GetBoolean()));
    }

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken);

    private static Task<HttpResponseMessage> SendPinAsync(HttpClient client, string uri, string pin) =>
        client.PostAsJsonAsync(uri, new { pin }, CancellationToken);

    private static Task<HttpResponseMessage> SendRenewalAsync(
        HttpClient client,
        string loanId,
        DateOnly? currentDueDate) =>
        client.PostAsJsonAsync(
            $"/v1/loans/{loanId}/renewal",
            new { pin = "1234", currentDueDate },
            CancellationToken);

    private static async Task<HttpResponseMessage> SendCheckoutAsync(
        HttpClient client,
        string bookId,
        string? idempotencyKey = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/v1/loans/checkouts")
        {
            Content = JsonContent.Create(new { bookId })
        };
        request.Headers.Add("Idempotency-Key", idempotencyKey ?? Guid.NewGuid().ToString());

        return await client.SendAsync(request, CancellationToken);
    }

    private static async Task<string> CreateCheckoutAsync(HttpClient client, string bookId)
    {
        var response = await SendCheckoutAsync(client, bookId);
        response.EnsureSuccessStatusCode();

        return $"/v1/loans/checkouts/{(await ReadAsync(response)).GetProperty("checkoutId").GetString()}";
    }
}
