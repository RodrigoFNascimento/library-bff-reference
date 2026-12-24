using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace WebApi.Tests.Integration;

public sealed class TimeZoneTests
{
    private readonly LibraryBffFixture _fixture;

    public TimeZoneTests(LibraryBffFixture fixture) => _fixture = fixture;

    [Fact]
    public void Startup_WhenTimeZoneIsConfigured_ShouldUseItInTimeProvider()
    {
        // Arrange
        using var factory = _fixture.WithWebHostBuilder(builder =>
            builder.UseSetting("Library:TimeZone", "Pacific/Kiritimati"));

        // Act
        var timeProvider = factory.Services.GetRequiredService<TimeProvider>();

        // Assert
        Assert.Equal(TimeSpan.FromHours(14), timeProvider.GetLocalNow().Offset);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Nowhere/Unknown")]
    public void Startup_WhenTimeZoneIsNotValid_ShouldFail(string timeZone)
    {
        // Arrange
        using var factory = _fixture.WithWebHostBuilder(builder => builder.UseSetting("Library:TimeZone", timeZone));

        // Act
        var exception = Assert.Throws<OptionsValidationException>(factory.CreateClient);

        // Assert
        Assert.Contains("TimeZone", exception.Message);
    }
}
