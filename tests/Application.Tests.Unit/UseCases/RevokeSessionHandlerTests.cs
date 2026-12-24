using Application.Repositories;
using Application.UseCases.Authentication.RevokeSession;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.UseCases;

public sealed class RevokeSessionHandlerTests
{
    [Fact]
    public async Task Handle_WhenRevocationFails_ShouldReturnFailure()
    {
        // Arrange
        var error = new Error("unavailable");
        var identityRepository = Substitute.For<IIdentityRepository>();
        identityRepository
            .RevokeSessionAsync("refresh-token", Arg.Any<CancellationToken>())
            .Returns(Result.Fail(error));

        // Act
        var result = await new RevokeSessionHandler(identityRepository).Handle(
            new RevokeSessionRequest("refresh-token"),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Same(error, Assert.Single(result.Errors));
    }
}
