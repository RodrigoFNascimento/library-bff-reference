using Domain.Loans;

namespace Domain.Tests.Unit.Loans;

public sealed class LoanLimitTests
{
    [Theory]
    [InlineData(5, 3, 2)]
    [InlineData(5, 5, 0)]
    [InlineData(5, 6, 0)]
    public void Available_WhenLoansAreInUse_ShouldNeverBeNegative(int maximum, int inUse, int expected)
    {
        // Act
        var available = new LoanLimit(maximum, inUse).Available;

        // Assert
        Assert.Equal(expected, available);
    }
}
