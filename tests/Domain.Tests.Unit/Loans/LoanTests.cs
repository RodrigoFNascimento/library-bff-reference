using Domain.Loans;

namespace Domain.Tests.Unit.Loans;

public sealed class LoanTests
{
    private static readonly DateOnly _dueDate = new(year: 2026, month: 3, day: 10);

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 0)]
    [InlineData(1, 0.50)]
    [InlineData(6, 3.00)]
    [InlineData(40, 20.00)]
    [InlineData(41, 20.00)]
    public void CalculateFine_WhenDaysPassFromDueDate_ShouldChargeDailyUpToMaximum(int days, decimal expected)
    {
        // Arrange
        var loan = CreateLoan();

        // Act
        var fine = loan.CalculateFine(_dueDate.AddDays(days));

        // Assert
        Assert.Equal(expected, fine);
    }

    [Theory]
    [InlineData(0, 0, false, null)]
    [InlineData(0, 1, false, null)]
    [InlineData(0, 2, false, RenewalRefusal.LimitReached)]
    [InlineData(0, 0, true, RenewalRefusal.ReservedByAnotherMember)]
    [InlineData(1, 2, true, RenewalRefusal.Overdue)]
    public void GetRenewalRefusal_WhenRulesAreEvaluated_ShouldReturnFirstRefusal(
        int daysAfterDueDate,
        int renewalCount,
        bool isReserved,
        RenewalRefusal? expected)
    {
        // Arrange
        var loan = CreateLoan() with
        {
            RenewalCount = renewalCount,
            IsReservedByAnotherMember = isReserved
        };

        // Act
        var refusal = loan.GetRenewalRefusal(_dueDate.AddDays(daysAfterDueDate));

        // Assert
        Assert.Equal(expected, refusal);
    }

    [Fact]
    public void GetRenewedDueDate_WhenRenewed_ShouldExtendFromCurrentDueDate()
    {
        // Act
        var renewedDueDate = CreateLoan().GetRenewedDueDate();

        // Assert
        Assert.Equal(new DateOnly(year: 2026, month: 3, day: 24), renewedDueDate);
    }

    private static Loan CreateLoan() =>
        new("loan-1", "Title", "Author", _dueDate, RenewalCount: 0, IsReservedByAnotherMember: false);
}
