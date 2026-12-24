using Application.Models.Identity;
using Application.Reasons.Security;
using Application.Services.AccessTokenIssuer;
using Application.Services.MemberAuthenticator;
using Application.UseCases.Authentication.AuthenticateMember;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.UseCases;

public sealed class AuthenticateMemberHandlerTests
{
    private static readonly AuthenticatedSession _session = TestData.CreateSession();
    private readonly IAccessTokenIssuer _accessTokenIssuer = Substitute.For<IAccessTokenIssuer>();
    private readonly IMemberAuthenticator _memberAuthenticator = Substitute.For<IMemberAuthenticator>();

    [Fact]
    public async Task Handle_WhenMemberIsAuthenticated_ShouldReturnBothTokens()
    {
        // Arrange
        var issuedAt = TestData.CreateTimeProvider().GetUtcNow();
        ConfigureAuthentication(_session);
        _accessTokenIssuer
            .Issue(_session.Member, _session.SessionId)
            .Returns(new IssuedToken("token", issuedAt, 60));

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.Equal(
            new AuthenticateMemberResponse("token", "Bearer", issuedAt, 60, _session.RefreshToken),
            result.Value);
    }

    [Fact]
    public async Task Handle_WhenCredentialsAreInvalid_ShouldNotIssueToken()
    {
        // Arrange
        var error = new SecurityError("invalid", SecurityFailures.InvalidCredentials);
        ConfigureAuthentication(error);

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
        ConfigureAuthentication(_session);
        _accessTokenIssuer
            .Issue(_session.Member, _session.SessionId)
            .Returns(error);

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.Same(error, Assert.Single(result.Errors));
    }

    private void ConfigureAuthentication(Result<AuthenticatedSession> result) =>
        _memberAuthenticator
            .AuthenticateAsync("ana", "password", Arg.Any<CancellationToken>())
            .Returns(result);

    private Task<Result<AuthenticateMemberResponse>> HandleAsync() =>
        new AuthenticateMemberHandler(_accessTokenIssuer, _memberAuthenticator).Handle(
            new AuthenticateMemberRequest("ana", "password"),
            TestContext.Current.CancellationToken);
}
