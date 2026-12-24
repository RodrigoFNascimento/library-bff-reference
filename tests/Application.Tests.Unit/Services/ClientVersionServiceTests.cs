using Application.Models.Client;
using Application.Reasons;
using Application.Repositories;
using Application.Services.ClientVersion;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.Services;

public sealed class ClientVersionServiceTests
{
    private readonly IAppManagementRepository _repository = Substitute.For<IAppManagementRepository>();
    private readonly ClientVersionService _sut;

    public ClientVersionServiceTests()
    {
        IReadOnlyList<AppVersionInfo> versions =
        [
            new(OperatingSystemFamily.Android, new SemanticVersion(2, 1, 0))
        ];

        _repository
            .GetAppVersionsAsync(Arg.Any<CancellationToken>())
            .Returns(Result.Ok(versions));

        _sut = new ClientVersionService(_repository);
    }

    [Theory]
    [InlineData("Android", 0)]
    [InlineData("android", 1)]
    public async Task CheckAsync_WhenVersionIsAllowed_ShouldSucceed(string platform, int patch)
    {
        // Act
        var result = await CheckAsync(platform, new SemanticVersion(2, 1, patch));

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task CheckAsync_WhenVersionIsOlder_ShouldRequireUpgrade()
    {
        // Act
        var result = await CheckAsync("Android", new SemanticVersion(2, 0, 9));

        // Assert
        var error = Assert.IsType<ClientUpgradeRequiredError>(Assert.Single(result.Errors));
        Assert.Equal(new SemanticVersion(2, 1, 0), error.MinimumVersion);
    }

    [Fact]
    public async Task CheckAsync_WhenPlatformIsUnknown_ShouldReturnBusinessError()
    {
        // Act
        var result = await CheckAsync("Other", new SemanticVersion(9, 0, 0));

        // Assert
        Assert.IsType<BusinessError>(Assert.Single(result.Errors));
    }

    [Theory]
    [InlineData("", "Client-Platform")]
    [InlineData("Android", "Client-Version")]
    public async Task CheckAsync_WhenHeaderIsMissing_ShouldReturnValidationError(string platform, string expectedField)
    {
        // Act
        var result = await CheckAsync(platform, version: null);

        // Assert
        var error = Assert.IsType<ValidationError>(Assert.Single(result.Errors));
        Assert.Equal(expectedField, Assert.Single(error.Errors).Key);
        await _repository.DidNotReceiveWithAnyArgs().GetAppVersionsAsync(TestContext.Current.CancellationToken);
    }

    private Task<Result> CheckAsync(string platform, SemanticVersion? version) =>
        _sut.CheckAsync(platform, version, TestContext.Current.CancellationToken);
}
