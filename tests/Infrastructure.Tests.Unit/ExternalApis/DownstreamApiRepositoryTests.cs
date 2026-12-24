using Application.Reasons;
using FluentResults;
using Infrastructure.Repositories.Fines;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Net;

namespace Infrastructure.Tests.Unit.ExternalApis;

public sealed class DownstreamApiRepositoryTests
{
    [Fact]
    public async Task CheckHealthAsync_WhenApiResponds_ShouldSendMarkedRequestToHealthPath()
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(HttpStatusCode.OK);
        var sut = new FineApiRepository(client);

        // Act
        var result = await sut.CheckHealthAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        var request = Assert.Single(handler.Requests);
        Assert.True(request.IsHealthCheck);
        Assert.Equal("https://api.example/base/health", request.Uri);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, typeof(ContentNotFoundError))]
    [InlineData(HttpStatusCode.Conflict, typeof(BusinessError))]
    [InlineData(HttpStatusCode.UnprocessableEntity, typeof(BusinessError))]
    [InlineData(HttpStatusCode.BadRequest, typeof(Error))]
    [InlineData(HttpStatusCode.InternalServerError, typeof(Error))]
    public async Task Send_WhenStatusIsNotSuccess_ShouldMapErrorType(HttpStatusCode statusCode, Type expectedType)
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(statusCode);

        // Act
        var result = await new FineApiRepository(client)
            .GetPendingFinesAsync("1001", TestContext.Current.CancellationToken);

        // Assert
        Assert.IsType(expectedType, Assert.Single(result.Errors));
    }

    [Fact]
    public async Task Send_WhenApiReturnsDetail_ShouldKeepItOnlyAsCause()
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.UnprocessableEntity,
            """{"detail":"internal detail"}""");

        // Act
        var result = await new FineApiRepository(client)
            .GetPendingFinesAsync("1001", TestContext.Current.CancellationToken);

        // Assert
        var error = Assert.Single(result.Errors);
        Assert.DoesNotContain("internal detail", error.Message);
        Assert.Equal("internal detail", Assert.Single(error.Reasons).Message);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("<html>")]
    [InlineData("""[{"fineId":"m1","reason":null,"amount":1}]""")]
    [InlineData("""[{"fineId":"m1","reason":"Late return"}]""")]
    public async Task Send_WhenBodyBreaksContract_ShouldFail(string content)
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(HttpStatusCode.OK, content);

        // Act
        var result = await new FineApiRepository(client)
            .GetPendingFinesAsync("1001", TestContext.Current.CancellationToken);

        // Assert
        Assert.Contains("unexpected format", Assert.Single(result.Errors).Message);
    }

    [Theory]
    [InlineData(typeof(HttpRequestException))]
    [InlineData(typeof(TimeoutRejectedException))]
    [InlineData(typeof(BrokenCircuitException))]
    public async Task Send_WhenConnectionFails_ShouldReturnFailure(Type exceptionType)
    {
        // Arrange
        var handler = new StubHttpMessageHandler(_ => throw (Exception)Activator.CreateInstance(exceptionType)!);
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.example/") };

        // Act
        var result = await new FineApiRepository(client)
            .GetPendingFinesAsync("1001", TestContext.Current.CancellationToken);

        // Assert
        var cause = Assert.IsType<ExceptionalError>(Assert.Single(Assert.Single(result.Errors).Reasons));
        Assert.IsType(exceptionType, cause.Exception);
    }

    [Fact]
    public async Task Send_WhenIdentifierHasReservedCharacters_ShouldEncodePathSegment()
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(HttpStatusCode.OK, "[]");

        // Act
        await new FineApiRepository(client)
            .GetPendingFinesAsync("../x?y", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(
            "https://api.example/base/members/..%2Fx%3Fy/fines?status=pending",
            Assert.Single(handler.Requests).Uri);
    }
}
