using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Tests.Unit.Services;

public sealed class LibraryTimeProviderTests
{
    [Theory]
    [InlineData("Pacific/Kiritimati", 14)]
    [InlineData("Pacific/Pago_Pago", -11)]
    public void GetLocalNow_WhenTimeZoneIsConfigured_ShouldUseItsOffset(string timeZone, int expectedOffsetInHours)
    {
        // Arrange
        var sut = new LibraryTimeProvider(Options.Create(new LibrarySettings { TimeZone = timeZone }));

        // Act
        var now = sut.GetLocalNow();

        // Assert
        Assert.Equal(TimeSpan.FromHours(expectedOffsetInHours), now.Offset);
    }

    [Theory]
    [InlineData("America/New_York", true)]
    [InlineData("UTC", true)]
    [InlineData("Nowhere/Unknown", false)]
    [InlineData("", false)]
    public void HasKnownTimeZone_WhenTimeZoneIsChecked_ShouldFindOnlyExistingOnes(string timeZone, bool expected)
    {
        // Act
        var result = new LibrarySettings { TimeZone = timeZone }.HasKnownTimeZone();

        // Assert
        Assert.Equal(expected, result);
    }
}
