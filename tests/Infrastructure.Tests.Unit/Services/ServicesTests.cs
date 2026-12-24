using Application.Models.Client;
using Application.Reasons;
using Application.Repositories;
using Application.Services.LibraryCards;
using Application.Services.UserAgentParser;
using Domain.Members;
using FluentResults;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using NSubstitute;
using System.Diagnostics;

namespace Infrastructure.Tests.Unit.Services;

public sealed class ServicesTests
{
    private readonly IFeatureManager _featureManager = Substitute.For<IFeatureManager>();

    [Fact]
    public void Pseudonymize_WhenKeyChanges_ShouldChangePseudonym()
    {
        // Arrange
        var first = CreateCryptographyService("key-1");
        var second = CreateCryptographyService("key-2");

        // Assert
        Assert.Equal(first.Pseudonymize("1001"), first.Pseudonymize("1001"));
        Assert.NotEqual(first.Pseudonymize("1001"), first.Pseudonymize("1002"));
        Assert.NotEqual(first.Pseudonymize("1001"), second.Pseudonymize("1001"));
    }

    [Theory]
    [InlineData("LibraryApp/1.2.3 (Android 15.0.0; build 45)", OperatingSystemFamily.Android, 15)]
    [InlineData("LibraryApp/1.2.3 (iOS 18.0.0; build 45)", OperatingSystemFamily.iOS, 18)]
    public void ParseUserAgent_WhenFormatIsKnown_ShouldReturnAllData(
        string userAgent,
        OperatingSystemFamily expectedOsFamily,
        int expectedOsMajorVersion)
    {
        // Act
        var info = new LibraryAppUserAgentParser().Parse(userAgent);

        // Assert
        Assert.Equal(
            new UserAgentInfo(
                expectedOsFamily,
                new SemanticVersion(1, 2, 3),
                Build: "45",
                new SemanticVersion(expectedOsMajorVersion, 0, 0)),
            info);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Mozilla/5.0")]
    [InlineData("xLibraryApp/1.2.3 (iOS 18.0.0; build 45)")]
    public void ParseUserAgent_WhenFormatIsUnknown_ShouldReturnNull(string? userAgent) =>
        Assert.Null(new LibraryAppUserAgentParser().Parse(userAgent));

    [Fact]
    public async Task ValidatePin_WhenFlagIsDisabled_ShouldNotCallApis()
    {
        // Arrange
        var cards = Substitute.For<ILibraryCardService>();
        var pins = Substitute.For<IPinRepository>();

        // Act
        var result = await new PinValidationService(_featureManager, cards, pins)
            .ValidateAsync("1001", "0000", TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(cards.ReceivedCalls());
        Assert.Empty(pins.ReceivedCalls());
    }

    [Fact]
    public async Task ValidatePin_WhenFlagIsEnabled_ShouldUsePrimaryCard()
    {
        // Arrange
        EnableFeature(FeatureFlags.PinValidation);
        var cards = Substitute.For<ILibraryCardService>();
        var pins = Substitute.For<IPinRepository>();
        cards
            .GetPrimaryCardAsync("1001", Arg.Any<CancellationToken>())
            .Returns(Result.Ok(new LibraryCard("LIB-000102", "Ana", LibraryCardStatus.Active, false, DateOnly.MaxValue)));
        pins
            .AuthenticateAsync("LIB-000102", "0000", Arg.Any<CancellationToken>())
            .Returns(Result.Fail(new BusinessError()));

        // Act
        var result = await new PinValidationService(_featureManager, cards, pins)
            .ValidateAsync("1001", "0000", TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsFailed);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void EnrichWithMember_WhenFlagChanges_ShouldTagEachValueWithItsOwnKey(bool isEnabled)
    {
        // Arrange
        if (isEnabled)
            EnableFeature(FeatureFlags.TelemetryEnrichment);

        using var activity = new Activity("test").Start();

        // Act
        new SpanEnricher(_featureManager).EnrichWithMember("1001", "session");

        // Assert
        Assert.Equal(isEnabled ? "1001" : null, activity.GetTagItem("user.id"));
        Assert.Equal(isEnabled ? "session" : null, activity.GetTagItem("session.id"));
    }

    private static CryptographyService CreateCryptographyService(string key) =>
        new(Options.Create(new EbookPartnerSettings { PseudonymKey = key }));

    private void EnableFeature(string name)
    {
        _featureManager
            .IsEnabledAsync(name)
            .Returns(true);
        _featureManager
            .IsEnabledAsync(name, Arg.Any<CancellationToken>())
            .Returns(true);
    }
}
