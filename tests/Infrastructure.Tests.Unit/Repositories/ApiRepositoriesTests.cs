using Application.Models.Identity;
using Application.Models.Client;
using Application.Reasons;
using Application.Reasons.Security;
using Domain.Branches;
using Domain.Checkouts;
using Domain.Members;
using Infrastructure.Repositories.Branches;
using Infrastructure.Repositories.Circulation;
using Infrastructure.Repositories.Identity;
using Infrastructure.Repositories.Members;
using Infrastructure.Repositories.Pins;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Net;

namespace Infrastructure.Tests.Unit.Repositories;

public sealed class ApiRepositoriesTests
{
    [Fact]
    public async Task GetOpeningHoursAsync_WhenCalledTwice_ShouldUseCache()
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.OK,
            """[{"dayOfWeek":0},{"dayOfWeek":1,"opensAt":"08:00:00","closesAt":"20:00:00"}]""");
        var sut = new BranchApiRepository(
            client,
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())));

        // Act
        await sut.GetOpeningHoursAsync("downtown", TestContext.Current.CancellationToken);
        var result = await sut.GetOpeningHoursAsync("downtown", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(
            [
                new OpeningHours(DayOfWeek.Sunday, OpensAt: null, ClosesAt: null),
                new OpeningHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(20, 0))
            ],
            result.Value);
        Assert.Single(handler.Requests);
    }

    [Theory]
    [InlineData("approved", CheckoutStatus.Approved)]
    [InlineData("pending_pin", CheckoutStatus.PinRequired)]
    [InlineData("denied", CheckoutStatus.Denied)]
    public async Task GetCheckoutAsync_WhenStatusIsKnown_ShouldMapToDomain(string status, CheckoutStatus expected)
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.OK,
            $$"""{"checkoutId":"checkout-1","status":"{{status}}"}""");

        // Act
        var result = await new CirculationApiRepository(client)
            .GetCheckoutAsync("1001", "checkout-1", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(new Checkout("checkout-1", expected), result.Value);
        Assert.EndsWith("/members/1001/checkouts/checkout-1", Assert.Single(handler.Requests).Uri);
    }

    [Fact]
    public async Task GetCheckoutAsync_WhenStatusIsUnknown_ShouldFail()
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.OK,
            """{"checkoutId":"checkout-1","status":"new-status"}""");

        // Act
        var result = await new CirculationApiRepository(client)
            .GetCheckoutAsync("1001", "checkout-1", TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsFailed);
    }

    [Fact]
    public async Task CreateCheckoutAsync_WhenSent_ShouldForwardIdempotencyKey()
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.OK,
            """{"checkoutId":"checkout-1","status":"approved"}""");

        // Act
        var result = await new CirculationApiRepository(client)
            .CreateCheckoutAsync("1001", "book", "key-1", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(new Checkout("checkout-1", CheckoutStatus.Approved), result.Value);
        var request = Assert.Single(handler.Requests);
        Assert.Equal("key-1", request.IdempotencyKey);
        Assert.Equal("""{"bookId":"book"}""", request.Body);
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict, "You have reached the limit of simultaneous loans.")]
    [InlineData(HttpStatusCode.UnprocessableEntity, "This request was already used to check out another book.")]
    public async Task CreateCheckoutAsync_WhenRefused_ShouldExplainTheReason(
        HttpStatusCode statusCode,
        string expectedMessage)
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(statusCode);

        // Act
        var result = await new CirculationApiRepository(client)
            .CreateCheckoutAsync("1001", "book", "key-1", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(expectedMessage, Assert.IsType<BusinessError>(Assert.Single(result.Errors)).Message);
    }

    [Fact]
    public async Task ConfirmCheckoutAsync_WhenSent_ShouldPostConfirmation()
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(HttpStatusCode.NoContent);

        // Act
        var result = await new CirculationApiRepository(client)
            .ConfirmCheckoutAsync("1001", "checkout-1", TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.EndsWith("/members/1001/checkouts/checkout-1/confirmation", request.Uri);
    }

    [Fact]
    public async Task RenewLoanAsync_WhenSent_ShouldPutNewDueDate()
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(HttpStatusCode.NoContent);

        // Act
        await new CirculationApiRepository(client).RenewLoanAsync(
            "1001",
            "loan-1",
            new DateOnly(year: 2026, month: 3, day: 24),
            TestContext.Current.CancellationToken);

        // Assert
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Put, request.Method);
        Assert.Equal("""{"dueDate":"2026-03-24"}""", request.Body);
    }

    [Theory]
    [InlineData("active", LibraryCardStatus.Active)]
    [InlineData("canceled", LibraryCardStatus.Canceled)]
    [InlineData("new-status", LibraryCardStatus.Blocked)]
    public async Task GetLibraryCardsAsync_WhenStatusIsReceived_ShouldMapSafely(
        string status,
        LibraryCardStatus expected)
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.OK,
            $$"""[{"cardNumber":"1","holderName":"Ana","status":"{{status}}","isDependent":false,"expiryDate":"2030-01-01"}]""");

        // Act
        var result = await new MemberApiRepository(client)
            .GetLibraryCardsAsync("1001", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(expected, Assert.Single(result.Value).Status);
    }

    [Theory]
    [InlineData(HttpStatusCode.UnprocessableEntity, "security.invalid_credentials")]
    [InlineData(HttpStatusCode.Locked, "security.authentication_temporarily_blocked")]
    public async Task AuthenticateMemberAsync_WhenRefused_ShouldReturnSecurityFailure(
        HttpStatusCode statusCode,
        string expectedCode)
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(statusCode);

        // Act
        var result = await new IdentityApiRepository(client)
            .AuthenticateMemberAsync(
                "ana",
                "password",
                OperatingSystemFamily.Android,
                TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(expectedCode, Assert.IsType<SecurityError>(Assert.Single(result.Errors)).FailureCode.Value);
    }

    [Fact]
    public async Task AuthenticateMemberAsync_WhenAccepted_ShouldMapSession()
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.OK,
            """{"sessionId":"session-1","memberId":"1001","name":"Ana","refreshToken":"first"}""");

        // Act
        var result = await new IdentityApiRepository(client)
            .AuthenticateMemberAsync(
                "ana",
                "password",
                OperatingSystemFamily.Android,
                TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(
            new AuthenticatedSession("session-1", new AuthenticatedMember("1001", "Ana"), "first"),
            result.Value);
    }

    [Fact]
    public async Task RefreshSessionAsync_WhenAccepted_ShouldMapSessionWithNewToken()
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.OK,
            """{"sessionId":"session-1","memberId":"1001","name":"Ana","refreshToken":"second"}""");

        // Act
        var result = await new IdentityApiRepository(client)
            .RefreshSessionAsync("first", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(
            new AuthenticatedSession("session-1", new AuthenticatedMember("1001", "Ana"), "second"),
            result.Value);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.EndsWith("/members/sessions/refresh", request.Uri);
        Assert.Equal("""{"refreshToken":"first"}""", request.Body);
        Assert.Null(request.IdempotencyKey);
    }

    [Fact]
    public async Task RefreshSessionAsync_WhenRefused_ShouldReturnInvalidRefreshToken()
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(HttpStatusCode.UnprocessableEntity);

        // Act
        var result = await new IdentityApiRepository(client)
            .RefreshSessionAsync("first", TestContext.Current.CancellationToken);

        // Assert
        var error = Assert.IsType<SecurityError>(Assert.Single(result.Errors));
        Assert.Equal(SecurityFailures.InvalidRefreshToken, error.FailureCode);
        Assert.Equal("Your session has ended. Log in again.", error.Message);
    }

    [Fact]
    public async Task RefreshSessionAsync_WhenApiIsUnavailable_ShouldNotReportEndedSession()
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(HttpStatusCode.ServiceUnavailable);

        // Act
        var result = await new IdentityApiRepository(client)
            .RefreshSessionAsync("first", TestContext.Current.CancellationToken);

        // Assert
        Assert.IsNotType<SecurityError>(Assert.Single(result.Errors));
    }

    [Fact]
    public async Task RevokeSessionAsync_WhenAccepted_ShouldSendRefreshToken()
    {
        // Arrange
        var (client, handler) = StubHttpMessageHandler.CreateClient(HttpStatusCode.NoContent);

        // Act
        var result = await new IdentityApiRepository(client)
            .RevokeSessionAsync("first", TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.EndsWith("/members/sessions/revocation", request.Uri);
        Assert.Equal("""{"refreshToken":"first"}""", request.Body);
    }

    [Theory]
    [InlineData(HttpStatusCode.UnprocessableEntity, "security.invalid_pin")]
    [InlineData(HttpStatusCode.Locked, "security.authentication_temporarily_blocked")]
    public async Task AuthenticatePin_WhenRefused_ShouldReturnSecurityError(
        HttpStatusCode statusCode,
        string expectedCode)
    {
        // Arrange
        var (client, _) = StubHttpMessageHandler.CreateClient(statusCode);

        // Act
        var result = await new PinApiRepository(client)
            .AuthenticateAsync("LIB-000102", "0000", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(
            expectedCode,
            Assert.IsType<SecurityError>(Assert.Single(result.Errors)).FailureCode.Value);
    }
}
