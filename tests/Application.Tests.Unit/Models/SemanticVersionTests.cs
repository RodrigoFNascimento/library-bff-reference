using Application.Models.Client;

namespace Application.Tests.Unit.Models;

public sealed class SemanticVersionTests
{
    [Theory]
    [InlineData("1.2.3", "1.2.3")]
    [InlineData("1.2.3-beta", "1.2.3")]
    public void TryParse_WhenValueIsValid_ShouldReturnVersion(string value, string expected)
    {
        // Act
        var wasParsed = SemanticVersion.TryParse(value, out var version);

        // Assert
        Assert.True(wasParsed);
        Assert.Equal(expected, version!.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1.2")]
    [InlineData("v1.2.3")]
    [InlineData("1.2.123456789")]
    public void TryParse_WhenValueIsInvalid_ShouldReturnFalse(string? value)
    {
        // Act
        var wasParsed = SemanticVersion.TryParse(value, out var version);

        // Assert
        Assert.False(wasParsed);
        Assert.Null(version);
    }

    [Theory]
    [InlineData("1.10.0", "1.9.9")]
    [InlineData("2.0.0", "1.99.99")]
    [InlineData("1.0.2", "1.0.1")]
    public void CompareTo_WhenVersionIsNewer_ShouldCompareNumerically(string newer, string older)
    {
        // Arrange
        Assert.True(SemanticVersion.TryParse(newer, out var newerVersion));
        Assert.True(SemanticVersion.TryParse(older, out var olderVersion));

        // Assert
        Assert.True(newerVersion!.CompareTo(olderVersion) > 0);
        Assert.True(olderVersion!.CompareTo(newerVersion) < 0);
    }

    [Fact]
    public void CompareTo_WhenOtherIsNull_ShouldBeGreater()
    {
        // Arrange
        Assert.True(SemanticVersion.TryParse("1.0.0", out var version));

        // Act
        var comparison = version!.CompareTo(null);

        // Assert
        Assert.True(comparison > 0);
    }
}
