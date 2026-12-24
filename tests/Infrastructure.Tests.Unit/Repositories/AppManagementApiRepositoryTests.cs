using Application.Models.Client;
using FluentResults;
using Infrastructure.Repositories.AppManagement;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using System.Net;

namespace Infrastructure.Tests.Unit.Repositories;

public sealed class AppManagementApiRepositoryTests : IDisposable
{
    private readonly MemoryCache _cache = new(new MemoryCacheOptions());
    private readonly ILogger<AppManagementApiRepository> _logger =
        Substitute.For<ILogger<AppManagementApiRepository>>();
    private readonly FakeTimeProvider _timeProvider = new();

    public void Dispose() => _cache.Dispose();

    [Fact]
    public async Task GetAppVersionsAsync_WhenPlatformIsUnknown_ShouldIgnoreIt()
    {
        // Arrange
        var handler = new StubHttpMessageHandler(_ => StubHttpMessageHandler.Json(
            HttpStatusCode.OK,
            """[{"platform":"Web","minimumVersion":"x"},{"platform":"ios","minimumVersion":"2.0.0"}]"""));

        // Act
        var result = await GetAsync(handler);

        // Assert
        Assert.Equal(
            new AppVersionInfo(OperatingSystemFamily.iOS, new SemanticVersion(2, 0, 0)),
            Assert.Single(result.Value));
    }

    [Theory]
    [InlineData(299, 1, 1)]
    [InlineData(300, 2, 2)]
    public async Task GetAppVersionsAsync_WhenRepeated_ShouldRefreshOnlyAfterFiveMinutes(
        int elapsedSeconds,
        int expectedCalls,
        int expectedMajor)
    {
        // Arrange
        var handler = new StubHttpMessageHandler(CreateVersions);
        await GetAsync(handler);
        _timeProvider.Advance(TimeSpan.FromSeconds(elapsedSeconds));

        // Act
        var result = await GetAsync(handler);

        // Assert
        Assert.Equal(expectedCalls, handler.Requests.Count);
        Assert.Equal(expectedMajor, Assert.Single(result.Value).MinimumVersion.Major);
    }

    [Theory]
    [InlineData(29, 2, 1)]
    [InlineData(30, 3, 3)]
    public async Task GetAppVersionsAsync_WhenApiFails_ShouldUseLastKnownVersionsAndRetryAfterThirtySeconds(
        int elapsedSeconds,
        int expectedCalls,
        int expectedMajor)
    {
        // Arrange
        var handler = new StubHttpMessageHandler(attempt => attempt == 2
            ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            : CreateVersions(attempt));
        await GetAsync(handler);
        _timeProvider.Advance(TimeSpan.FromMinutes(5));

        // Act
        var duringOutage = await GetAsync(handler);
        _timeProvider.Advance(TimeSpan.FromSeconds(elapsedSeconds));
        var afterwards = await GetAsync(handler);

        // Assert
        Assert.Equal(1, Assert.Single(duringOutage.Value).MinimumVersion.Major);
        Assert.Equal(expectedMajor, Assert.Single(afterwards.Value).MinimumVersion.Major);
        Assert.Equal(expectedCalls, handler.Requests.Count);
        var log = Assert.Single(_logger.ReceivedCalls()).GetArguments();
        Assert.Equal(LogLevel.Warning, log[0]);
        Assert.Contains("Cause: App management API responded with status 503.", log[2]?.ToString());
    }

    [Fact]
    public async Task GetAppVersionsAsync_WhenNewVersionIsInvalid_ShouldUseLastKnownVersions()
    {
        // Arrange
        var handler = new StubHttpMessageHandler(attempt => attempt == 1
            ? CreateVersions(attempt)
            : StubHttpMessageHandler.Json(HttpStatusCode.OK, """[{"platform":"iOS","minimumVersion":"x"}]"""));
        await GetAsync(handler);
        _timeProvider.Advance(TimeSpan.FromMinutes(5));

        // Act
        var result = await GetAsync(handler);

        // Assert
        Assert.Equal(1, Assert.Single(result.Value).MinimumVersion.Major);
        Assert.Contains(
            "The minimum version configured for iOS is invalid.",
            Assert.Single(_logger.ReceivedCalls()).GetArguments()[2]?.ToString());
    }

    [Fact]
    public async Task GetAppVersionsAsync_WhenApiFailsAndNothingIsKnown_ShouldFailWithoutLogging()
    {
        // Arrange
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        // Act
        var result = await GetAsync(handler);

        // Assert
        Assert.True(result.IsFailed);
        Assert.Empty(_logger.ReceivedCalls());
    }

    private static HttpResponseMessage CreateVersions(int major) =>
        StubHttpMessageHandler.Json(
            HttpStatusCode.OK,
            $$"""[{"platform":"iOS","minimumVersion":"{{major}}.0.0"}]""");

    // The repository is transient in the application: only the cache is shared between requests.
    private Task<Result<IReadOnlyList<AppVersionInfo>>> GetAsync(StubHttpMessageHandler handler) =>
        new AppManagementApiRepository(
            new HttpClient(handler) { BaseAddress = new Uri("https://api.example/") },
            _cache,
            _logger,
            _timeProvider)
            .GetAppVersionsAsync(TestContext.Current.CancellationToken);
}
