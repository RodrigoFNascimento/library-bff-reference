using Application.Repositories;
using Domain.Branches;
using FluentResults;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net;
using WebApi.Handlers;

namespace WebApi.Tests.Integration;

public sealed class UnhandledExceptionTests
{
    private readonly LibraryBffFixture _fixture;

    public UnhandledExceptionTests(LibraryBffFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Request_WhenExceptionIsUnhandled_ShouldLogMemberAndSessionOnce()
    {
        // Arrange
        using var recorder = new LogRecorder();
        using var loggerFactory = LoggerFactory.Create(logging => logging.AddProvider(recorder));
        var client = await _fixture.CreateMemberClientAsync(
            "ana",
            builder => builder.ConfigureTestServices(services => services
                .AddSingleton(loggerFactory)
                .AddSingleton<IBranchRepository, ThrowingBranchRepository>()));

        // Act
        var response = await client.GetAsync(
            "/v1/branches/downtown/opening-hours",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var entry = Assert.Single(
            recorder.Entries,
            entry => entry.Category == typeof(GlobalExceptionHandler).FullName);
        Assert.IsType<InvalidOperationException>(entry.Exception);
        Assert.Equal("1001", entry.ScopeProperties["user.id"]);
        Assert.False(string.IsNullOrEmpty(entry.ScopeProperties["session.id"] as string));
    }

    private sealed class ThrowingBranchRepository : IBranchRepository
    {
        public Task<Result> CheckHealthAsync(CancellationToken cancellationToken) =>
            Task.FromResult(Result.Ok());

        public Task<Result<IReadOnlyList<OpeningHours>>> GetOpeningHoursAsync(
            string branchId,
            CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Unexpected failure.");
    }
}
