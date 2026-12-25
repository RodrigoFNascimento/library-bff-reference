using Application.Messaging;
using Application.Models.Identity;
using Application.Reasons.Security;
using Application.UseCases.Authentication.AuthenticateMember;
using Application.UseCases.Authentication.RefreshSession;
using Application.UseCases.Authentication.RevokeSession;
using Application.UseCases.Discovery.GetSigningKeys;
using FluentResults;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using WebApi.Endpoints.Authentication.V1;
using WebApi.Endpoints.Authentication.V1.Login;
using WebApi.Endpoints.Authentication.V1.Logout;
using WebApi.Endpoints.Authentication.V1.Refresh;
using WebApi.Endpoints.Discovery.GetJwks;

namespace WebApi.Tests.Unit;

public sealed class AuthenticationHandlersTests
{
    private readonly ISender _sender = Substitute.For<ISender>();

    [Fact]
    public async Task Login_WhenMemberIsAuthenticated_ShouldReturnTokensThatAreNotStored()
    {
        // Arrange
        ConfigureLogin(new AuthenticateMemberResponse("token", "Bearer", DateTimeOffset.UnixEpoch, 60, "refresh"));
        var context = HttpResults.CreateContext();

        // Act
        await (await LoginAsync(context.Response)).ExecuteAsync(context);

        // Assert
        var body = HttpResults.ReadBody(context);
        Assert.Equal(200, context.Response.StatusCode);
        Assert.Equal("no-store", context.Response.Headers.CacheControl.ToString());
        Assert.Equal("token", body.GetProperty("access_token").GetString());
        Assert.Equal("Bearer", body.GetProperty("token_type").GetString());
        Assert.Equal(60, body.GetProperty("expires_in").GetInt32());
        Assert.Equal(DateTimeOffset.UnixEpoch, body.GetProperty("issued_at").GetDateTimeOffset());
        Assert.Equal("refresh", body.GetProperty("refresh_token").GetString());
    }

    [Fact]
    public async Task Login_WhenCredentialsAreInvalid_ShouldReturn401()
    {
        // Arrange
        ConfigureLogin(new SecurityError("invalid", SecurityFailures.InvalidCredentials));

        // Act
        var (response, _) = await HttpResults.ExecuteAsync(
            await LoginAsync(HttpResults.CreateContext().Response));

        // Assert
        Assert.Equal(401, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WhenSessionIsRenewed_ShouldReturnTokensThatAreNotStored()
    {
        // Arrange
        _sender
            .Send(new RefreshSessionRequest("first"), Arg.Any<CancellationToken>())
            .Returns(new RefreshSessionResponse("token", "Bearer", DateTimeOffset.UnixEpoch, 60, "second"));
        var context = HttpResults.CreateContext();

        // Act
        var result = await RefreshHandler.Handle(
            new RefreshTokenRequest("first"),
            context.Response,
            _sender,
            HttpResults.Mapper,
            TestContext.Current.CancellationToken);
        await result.ExecuteAsync(context);

        // Assert
        var body = HttpResults.ReadBody(context);
        Assert.Equal(200, context.Response.StatusCode);
        Assert.Equal("no-store", context.Response.Headers.CacheControl.ToString());
        Assert.Equal("token", body.GetProperty("access_token").GetString());
        Assert.Equal("Bearer", body.GetProperty("token_type").GetString());
        Assert.Equal(60, body.GetProperty("expires_in").GetInt32());
        Assert.Equal(DateTimeOffset.UnixEpoch, body.GetProperty("issued_at").GetDateTimeOffset());
        Assert.Equal("second", body.GetProperty("refresh_token").GetString());
    }

    [Fact]
    public async Task Logout_WhenSessionIsRevoked_ShouldReturn204()
    {
        // Arrange
        _sender
            .Send(new RevokeSessionRequest("first"), Arg.Any<CancellationToken>())
            .Returns(Result.Ok());
        var context = HttpResults.CreateContext();

        // Act
        var result = await LogoutHandler.Handle(
            new RefreshTokenRequest("first"),
            _sender,
            HttpResults.Mapper,
            TestContext.Current.CancellationToken);
        await result.ExecuteAsync(context);

        // Assert
        Assert.Equal(204, context.Response.StatusCode);
    }

    [Fact]
    public async Task GetJwks_WhenKeyIsAvailable_ShouldReturnStandardFormat()
    {
        // Arrange
        _sender
            .Send(new GetSigningKeysRequest(), Arg.Any<CancellationToken>())
            .Returns(new GetSigningKeysResponse([new PublicSigningKey("key-1", "RS256", "modulus", "exponent")]));

        // Act
        var (response, body) = await HttpResults.ExecuteAsync(await GetJwksHandler.Handle(
            _sender,
            HttpResults.Mapper,
            TestContext.Current.CancellationToken));

        // Assert
        Assert.Equal(200, response.StatusCode);
        Assert.Equal(
            """{"keys":[{"kty":"RSA","use":"sig","kid":"key-1","alg":"RS256","n":"modulus","e":"exponent"}]}""",
            body.GetRawText());
    }

    private void ConfigureLogin(Result<AuthenticateMemberResponse> result) =>
        _sender
            .Send(new AuthenticateMemberRequest("ana", "password"), Arg.Any<CancellationToken>())
            .Returns(result);

    private Task<IResult> LoginAsync(HttpResponse httpResponse) =>
        LoginHandler.Handle(
            new LoginRequest("ana", "password"),
            httpResponse,
            _sender,
            HttpResults.Mapper,
            TestContext.Current.CancellationToken);
}
