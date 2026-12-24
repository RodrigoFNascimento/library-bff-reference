using Application.Repositories;
using FluentResults;
using Infrastructure.HealthChecks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Internal;
using NSubstitute;

namespace Infrastructure.Tests.Unit.HealthChecks;

public sealed class ExternalApiHealthCheckTests : IDisposable
{
    private readonly MemoryCache _cache;
    private readonly ISystemClock _clock = Substitute.For<ISystemClock>();
    private readonly IFineRepository _repository = Substitute.For<IFineRepository>();
    private DateTimeOffset _now = DateTimeOffset.UnixEpoch;

    public ExternalApiHealthCheckTests()
    {
        _clock.UtcNow
            .Returns(_ => _now);
        _cache = new MemoryCache(new MemoryCacheOptions { Clock = _clock });
    }

    public void Dispose() => _cache.Dispose();

    [Fact]
    public async Task CheckHealthAsync_WhenApiResponds_ShouldBeHealthy()
    {
        // Arrange
        _repository.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(Result.Ok());

        // Act
        var healthCheckResult = await CheckHealthAsync(_repository);

        // Assert
        Assert.Equal(HealthStatus.Healthy, healthCheckResult.Status);
    }

    [Fact]
    public async Task CheckHealthAsync_WhenApiFails_ShouldBeDegraded()
    {
        // Arrange
        _repository.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(Result.Fail("Connection failure."));

        // Act
        var healthCheckResult = await CheckHealthAsync(_repository);

        // Assert
        Assert.Equal(HealthStatus.Degraded, healthCheckResult.Status);
        Assert.Equal("Connection failure.", healthCheckResult.Description);
    }

    [Theory]
    [InlineData(4, 1)]
    [InlineData(5, 2)]
    public async Task CheckHealthAsync_WhenRepeated_ShouldReuseTheResultForFiveSeconds(
        int elapsedSeconds,
        int expectedCalls)
    {
        // Arrange
        _repository.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(Result.Ok());
        await CheckHealthAsync(_repository);
        _now = _now.AddSeconds(elapsedSeconds);

        // Act
        await CheckHealthAsync(_repository);

        // Assert
        await _repository.Received(expectedCalls).CheckHealthAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CheckHealthAsync_WhenApisAreDifferent_ShouldNotShareTheResult()
    {
        // Arrange
        var otherRepository = Substitute.For<IPinRepository>();
        _repository.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(Result.Ok());
        otherRepository.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(Result.Fail("Connection failure."));
        await CheckHealthAsync(_repository);

        // Act
        var healthCheckResult = await CheckHealthAsync(otherRepository);

        // Assert
        Assert.Equal(HealthStatus.Degraded, healthCheckResult.Status);
    }

    [Fact]
    public async Task CheckHealthAsync_WhenOneCallerGivesUp_ShouldKeepTheCheckForTheOthers()
    {
        // Arrange
        var completion = new TaskCompletionSource<Result>();
        _repository.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(completion.Task);
        using var cancellation = new CancellationTokenSource();
        var abandonedCheck = CheckHealthAsync(_repository, cancellation.Token);

        // Act
        await cancellation.CancelAsync();
        var otherCheck = CheckHealthAsync(_repository);
        completion.SetResult(Result.Ok());

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => abandonedCheck);
        Assert.Equal(HealthStatus.Healthy, (await otherCheck).Status);
        await _repository.Received(1).CheckHealthAsync(CancellationToken.None);
    }

    private Task<HealthCheckResult> CheckHealthAsync<TRepository>(
        TRepository repository,
        CancellationToken? cancellationToken = null)
        where TRepository : IHealthCheckable =>
        new ExternalApiHealthCheck<TRepository>(_cache, repository).CheckHealthAsync(
            new HealthCheckContext(),
            cancellationToken ?? TestContext.Current.CancellationToken);
}
