using Application.Messaging;
using Application.UseCases.Sso.IssueEbookPartnerToken;
using NSubstitute;
using System.Security.Claims;
using HttpHandler = WebApi.Endpoints.Sso.V1.IssueEbookPartnerToken.IssueEbookPartnerTokenHandler;

namespace WebApi.Tests.Unit;

public sealed class SsoHandlersTests
{
    [Fact]
    public async Task IssueEbookPartnerToken_WhenTokenIsIssued_ShouldReturnTokenThatIsNotStored()
    {
        // Arrange
        var sender = Substitute.For<ISender>();
        sender
            .Send(new IssueEbookPartnerTokenRequest("1001"), Arg.Any<CancellationToken>())
            .Returns(new IssueEbookPartnerTokenResponse("token", DateTimeOffset.UnixEpoch, 60));
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", "1001")]));
        var context = HttpResults.CreateContext();

        // Act
        var result = await HttpHandler.Handle(
            user,
            context.Response,
            sender,
            HttpResults.Mapper,
            TestContext.Current.CancellationToken);
        await result.ExecuteAsync(context);

        // Assert
        var body = HttpResults.ReadBody(context);
        Assert.Equal(200, context.Response.StatusCode);
        Assert.Equal("no-store", context.Response.Headers.CacheControl.ToString());
        Assert.Equal("token", body.GetProperty("access_token").GetString());
        Assert.Equal(60, body.GetProperty("expires_in").GetInt32());
        Assert.Equal(DateTimeOffset.UnixEpoch, body.GetProperty("issued_at").GetDateTimeOffset());
    }
}
