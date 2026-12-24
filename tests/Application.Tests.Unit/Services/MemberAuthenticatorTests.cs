using Application.Models.Client;
using Application.Models.Identity;
using Application.Providers;
using Application.Reasons.Security;
using Application.Repositories;
using Application.Services.MemberAuthenticator;
using Application.Services.SpanEnricher;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.Services;

public sealed class MemberAuthenticatorTests
{
    private readonly IHttpContextProvider _httpContextProvider = Substitute.For<IHttpContextProvider>();
    private readonly IIdentityRepository _identityRepository = Substitute.For<IIdentityRepository>();
    private readonly ISpanEnricher _spanEnricher = Substitute.For<ISpanEnricher>();
    private readonly MemberAuthenticator _sut;

    public MemberAuthenticatorTests()
    {
        _httpContextProvider
            .GetClientPlatform()
            .Returns("android");
        _sut = new MemberAuthenticator(_httpContextProvider, _identityRepository, _spanEnricher);
    }

    [Fact]
    public async Task AuthenticateAsync_WhenCredentialsAreValid_ShouldRegisterSuccess()
    {
        // Arrange
        ConfigureAuthentication(new AuthenticatedMember(TestData.MemberId, "Ana"));

        // Act
        var result = await AuthenticateAsync();

        // Assert
        Assert.Equal(TestData.MemberId, result.Value.MemberId);
        _spanEnricher.Received(1).AddAuthenticationEvent(TestData.MemberId, wasAuthenticated: true);
    }

    [Fact]
    public async Task AuthenticateAsync_WhenCredentialsAreInvalid_ShouldReturnFailureWithoutThrowing()
    {
        // Arrange
        ConfigureAuthentication(new SecurityError("invalid", SecurityFailures.InvalidCredentials));

        // Act
        var result = await AuthenticateAsync();

        // Assert
        Assert.True(result.IsFailed);
        _spanEnricher.Received(1).AddAuthenticationEvent(memberId: null, wasAuthenticated: false);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Other")]
    [InlineData("7")]
    public async Task AuthenticateAsync_WhenPlatformIsInvalid_ShouldNotCallIdentity(string platform)
    {
        // Arrange
        _httpContextProvider
            .GetClientPlatform()
            .Returns(platform);

        // Act
        var result = await AuthenticateAsync();

        // Assert
        Assert.IsType<SecurityError>(Assert.Single(result.Errors));
        await _identityRepository.DidNotReceiveWithAnyArgs()
            .AuthenticateMemberAsync(default!, default!, default, TestContext.Current.CancellationToken);
    }

    private void ConfigureAuthentication(Result<AuthenticatedMember> result) =>
        _identityRepository
            .AuthenticateMemberAsync("ana", "password", OperatingSystemFamily.Android, Arg.Any<CancellationToken>())
            .Returns(result);

    private Task<Result<AuthenticatedMember>> AuthenticateAsync() =>
        _sut.AuthenticateAsync("ana", "password", TestContext.Current.CancellationToken);
}
