using Domain.Loans;

namespace Domain.Tests.Unit.Loans;

public sealed class DigitalLoanTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void IsActive_WhenComparedWithExpiration_ShouldIncludeLastDay(int daysAfterExpiration, bool expected)
    {
        // Arrange
        var expiresOn = new DateOnly(year: 2026, month: 3, day: 10);
        var loan = new DigitalLoan("digital-1", "Title", "Author", expiresOn, "EPUB");

        // Act
        var isActive = loan.IsActive(expiresOn.AddDays(daysAfterExpiration));

        // Assert
        Assert.Equal(expected, isActive);
    }
}
