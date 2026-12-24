using Infrastructure.Repositories.ApplicationAuthentication;
using Infrastructure.Settings;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using NSubstitute;
using System.Net;

namespace Infrastructure.Tests.Unit.Repositories;

public sealed class ApplicationAuthenticationRepositoryTests
{
    [Fact]
    public async Task AuthenticateAsync_WhenTokenIsCached_ShouldReuseIt()
    {
        // Arrange
        var (sut, handler) = CreateSut(expiresIn: 3600);

        // Act
        await sut.AuthenticateAsync(bypassCache: false, TestContext.Current.CancellationToken);
        var result = await sut.AuthenticateAsync(bypassCache: false, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal("abc", result.Value);
        Assert.Equal("https://api.example/base/oauth/token", Assert.Single(handler.Requests).Uri);
    }

    [Fact]
    public async Task AuthenticateAsync_WhenCacheIsBypassed_ShouldRequestNewToken()
    {
        // Arrange
        var (sut, handler) = CreateSut(expiresIn: 3600);

        // Act
        await sut.AuthenticateAsync(bypassCache: false, TestContext.Current.CancellationToken);
        await sut.AuthenticateAsync(bypassCache: true, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task AuthenticateAsync_WhenLifetimeIsWithinMargin_ShouldNotCache()
    {
        // Arrange
        var (sut, handler) = CreateSut(expiresIn: 10);

        // Act
        await sut.AuthenticateAsync(bypassCache: false, TestContext.Current.CancellationToken);
        await sut.AuthenticateAsync(bypassCache: false, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task AuthenticateAsync_WhenSecretHasReservedCharacters_ShouldEncodeForm()
    {
        // Arrange
        var (sut, handler) = CreateSut(expiresIn: 3600);

        // Act
        await sut.AuthenticateAsync(bypassCache: false, TestContext.Current.CancellationToken);

        // Assert
        Assert.Contains("client_secret=a%26b%3Dc", Assert.Single(handler.Requests).Body);
    }

    private static (ApplicationAuthenticationRepository Sut, StubHttpMessageHandler Handler) CreateSut(int expiresIn)
    {
        var (client, handler) = StubHttpMessageHandler.CreateClient(
            HttpStatusCode.OK,
            $$"""{"access_token":"abc","expires_in":{{expiresIn}}}""");
        var credentials = Substitute.For<IOptionsMonitor<ApplicationCredentials>>();
        credentials
            .CurrentValue
            .Returns(new ApplicationCredentials { Username = "app", Password = "a&b=c" });
        var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));

        return (new ApplicationAuthenticationRepository(client, cache, credentials), handler);
    }
}
