using Application.Models.Identity;
using Application.Reasons.Security;
using Application.Repositories;
using Application.Services.AccessTokenIssuer;
using Application.UseCases.Authentication.RefreshSession;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.UseCases;

public sealed class RefreshSessionHandlerTests
{
    private static readonly AuthenticatedSession _session = TestData.CreateSession();
    private readonly IAccessTokenIssuer _accessTokenIssuer = Substitute.For<IAccessTokenIssuer>();
    private readonly IIdentityRepository _identityRepository = Substitute.For<IIdentityRepository>();

    [Fact]
    public async Task Handle_WhenSessionIsRenewed_ShouldReturnNewTokensForSameSession()
    {
        // Arrange
        var issuedAt = TestData.CreateTimeProvider().GetUtcNow();
        ConfigureRefresh(_session);
        _accessTokenIssuer
            .Issue(_session.Member, _session.SessionId)
            .Returns(new IssuedToken("token", issuedAt, 60));

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.Equal(
            new RefreshSessionResponse("token", "Bearer", issuedAt, 60, _session.RefreshToken),
            result.Value);
    }

    [Fact]
    public async Task Handle_WhenRefreshTokenIsRefused_ShouldNotIssueToken()
    {
        // Arrange
        var error = new SecurityError("ended", SecurityFailures.InvalidRefreshToken);
        ConfigureRefresh(error);

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.Same(error, Assert.Single(result.Errors));
        Assert.Empty(_accessTokenIssuer.ReceivedCalls());
    }

    [Fact]
    public async Task Handle_WhenTokenCannotBeSigned_ShouldReturnFailure()
    {
        // Arrange
        var error = new Error("certificate");
        ConfigureRefresh(_session);
        _accessTokenIssuer
            .Issue(_session.Member, _session.SessionId)
            .Returns(error);

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.Same(error, Assert.Single(result.Errors));
    }

    private void ConfigureRefresh(Result<AuthenticatedSession> result) =>
        _identityRepository
            .RefreshSessionAsync("used-token", Arg.Any<CancellationToken>())
            .Returns(result);

    private Task<Result<RefreshSessionResponse>> HandleAsync() =>
        new RefreshSessionHandler(_accessTokenIssuer, _identityRepository).Handle(
            new RefreshSessionRequest("used-token"),
            TestContext.Current.CancellationToken);
}
