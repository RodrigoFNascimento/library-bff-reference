using Application.Repositories;
using Infrastructure.ExternalApis;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using System.Net;

namespace Infrastructure.Tests.Unit.ExternalApis;

public sealed class DownstreamResilienceTests
{
    private const string ApiName = "Test";

    private readonly IApplicationAuthenticationRepository _authenticationRepository =
        Substitute.For<IApplicationAuthenticationRepository>();

    public DownstreamResilienceTests()
    {
        _authenticationRepository
            .AuthenticateAsync(bypassCache: false, Arg.Any<CancellationToken>())
            .Returns("cached-token");
        _authenticationRepository
            .AuthenticateAsync(bypassCache: true, Arg.Any<CancellationToken>())
            .Returns("new-token");
    }

    [Fact]
    public async Task Send_WhenGetFailsTransiently_ShouldRetry()
    {
        // Arrange
        var handler = CreateHandler(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);

        // Act
        var response = await SendAsync(handler, new HttpRequestMessage(HttpMethod.Get, "books"));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task Send_WhenPostFailsWithoutIdempotencyKey_ShouldNotRetry()
    {
        // Arrange
        var handler = CreateHandler(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);

        // Act
        var response = await SendAsync(handler, new HttpRequestMessage(HttpMethod.Post, "books"));

        // Assert
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Send_WhenPostFailsWithIdempotencyKey_ShouldRetry()
    {
        // Arrange
        var handler = CreateHandler(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);
        var request = new HttpRequestMessage(HttpMethod.Post, "books");
        request.Headers.Add("Idempotency-Key", "key");

        // Act
        await SendAsync(handler, request);

        // Assert
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task Send_WhenTokenIsRejected_ShouldRepeatOnceWithNewToken()
    {
        // Arrange
        var handler = CreateHandler(HttpStatusCode.Unauthorized, HttpStatusCode.OK);

        // Act
        var response = await SendAsync(handler, new HttpRequestMessage(HttpMethod.Post, "books"));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["cached-token", "new-token"], handler.Requests.Select(request => request.Token));
    }

    [Fact]
    public async Task Send_WhenRequestIsHealthCheck_ShouldNotAuthenticateNorRetry()
    {
        // Arrange
        var handler = CreateHandler(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);
        var request = new HttpRequestMessage(HttpMethod.Get, "health");
        request.MarkAsHealthCheck();

        // Act
        await SendAsync(handler, request);

        // Assert
        Assert.Null(Assert.Single(handler.Requests).Token);
    }

    [Fact]
    public async Task Send_WhenOnlyThePathMatchesTheHealthCheck_ShouldAuthenticateAndRetry()
    {
        // Arrange
        var handler = CreateHandler(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);

        // Act
        await SendAsync(handler, new HttpRequestMessage(HttpMethod.Get, "checkouts/health"));

        // Assert
        Assert.Equal(["cached-token", "cached-token"], handler.Requests.Select(request => request.Token));
    }

    private static StubHttpMessageHandler CreateHandler(params HttpStatusCode[] statusCodes) =>
        new(attempt => new HttpResponseMessage(statusCodes[Math.Min(attempt, statusCodes.Length) - 1]));

    private async Task<HttpResponseMessage> SendAsync(StubHttpMessageHandler handler, HttpRequestMessage request)
    {
        var services = new ServiceCollection();
        services
            .AddLogging()
            .AddSingleton(_authenticationRepository)
            .Configure<ExternalApiSettings>(ApiName, settings =>
            {
                settings.Url = "https://api.example/";
                settings.Resilience.Retry.Delay = TimeSpan.Zero;
            })
            .AddHttpClient(ApiName)
            .ConfigureExternalApi(ApiName)
            .AddApplicationAuthentication()
            .AddDownstreamResilience(ApiName)
            .ConfigurePrimaryHttpMessageHandler(() => handler);

        await using var provider = services.BuildServiceProvider();

        return await provider
            .GetRequiredService<IHttpClientFactory>()
            .CreateClient(ApiName)
            .SendAsync(request, TestContext.Current.CancellationToken);
    }
}
