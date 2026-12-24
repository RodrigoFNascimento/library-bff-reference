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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Send_WhenBodyStalls_ShouldTimeOutTheAttemptAndRetry(bool isTokenEndpoint)
    {
        // Arrange
        var stalledContent = new StalledContent();
        var handler = new StubHttpMessageHandler(attempt => attempt == 1
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = stalledContent }
            : StubHttpMessageHandler.Json(HttpStatusCode.OK, "[]"));
        await using var provider = CreateProvider(
            handler,
            settings => settings.Resilience.AttemptTimeout.Timeout = TimeSpan.FromMilliseconds(100),
            isTokenEndpoint);

        // Act
        var content = await CreateClient(provider)
            .GetStringAsync("books", TestContext.Current.CancellationToken)
            .WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal("[]", content);
        Assert.Equal(2, handler.Requests.Count);
        Assert.True(stalledContent.IsDisposed);
    }

    private static StubHttpMessageHandler CreateHandler(params HttpStatusCode[] statusCodes) =>
        new(attempt => new HttpResponseMessage(statusCodes[Math.Min(attempt, statusCodes.Length) - 1]));

    private static HttpClient CreateClient(ServiceProvider provider) =>
        provider.GetRequiredService<IHttpClientFactory>().CreateClient(ApiName);

    private async Task<HttpResponseMessage> SendAsync(StubHttpMessageHandler handler, HttpRequestMessage request)
    {
        await using var provider = CreateProvider(handler);

        return await CreateClient(provider).SendAsync(request, TestContext.Current.CancellationToken);
    }

    private ServiceProvider CreateProvider(
        StubHttpMessageHandler handler,
        Action<ExternalApiSettings>? configure = null,
        bool isTokenEndpoint = false)
    {
        var services = new ServiceCollection();
        var clientBuilder = services
            .AddLogging()
            .AddSingleton(_authenticationRepository)
            .Configure<ExternalApiSettings>(ApiName, settings =>
            {
                settings.Url = "https://api.example/";
                settings.Resilience.Retry.Delay = TimeSpan.Zero;
                configure?.Invoke(settings);
            })
            .AddHttpClient(ApiName)
            .ConfigureExternalApi(ApiName)
            .ConfigurePrimaryHttpMessageHandler(() => handler);

        if (isTokenEndpoint)
            clientBuilder.AddTokenEndpointResilience(ApiName);
        else
            clientBuilder.AddApplicationAuthentication().AddDownstreamResilience(ApiName);

        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Simulates a body that never ends.
    /// </summary>
    private sealed class StalledContent : HttpContent
    {
        public bool IsDisposed { get; private set; }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
            SerializeToStreamAsync(stream, context, CancellationToken.None);

        protected override Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context,
            CancellationToken cancellationToken) =>
            Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }

        protected override void Dispose(bool disposing)
        {
            IsDisposed = true;
            base.Dispose(disposing);
        }
    }
}
