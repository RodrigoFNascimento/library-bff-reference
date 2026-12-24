using Domain.Members;

namespace Domain.Tests.Unit.Members;

public sealed class LibraryCardTests
{
    private static readonly DateOnly _today = new(year: 2026, month: 3, day: 10);

    [Theory]
    [InlineData(LibraryCardStatus.Active, false, 0, true)]
    [InlineData(LibraryCardStatus.Active, false, -1, false)]
    [InlineData(LibraryCardStatus.Active, true, 1, false)]
    [InlineData(LibraryCardStatus.Blocked, false, 1, false)]
    [InlineData(LibraryCardStatus.Canceled, false, 1, false)]
    public void IsEligibleToBePrimary_WhenEvaluated_ShouldRequireActiveValidHolderCard(
        LibraryCardStatus status,
        bool isDependent,
        int daysUntilExpiration,
        bool expected)
    {
        // Arrange
        var card = CreateCard() with
        {
            Status = status,
            IsDependent = isDependent,
            ExpiresOn = _today.AddDays(daysUntilExpiration)
        };

        // Act
        var isEligible = card.IsEligibleToBePrimary(_today);

        // Assert
        Assert.Equal(expected, isEligible);
    }

    private static LibraryCard CreateCard() =>
        new("LIB-000102", "Ana Example", LibraryCardStatus.Active, IsDependent: false, _today);
}
