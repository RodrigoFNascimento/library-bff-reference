using Domain.Branches;

namespace Domain.Tests.Unit.Branches;

public sealed class OpeningHoursTests
{
    [Fact]
    public void IsClosed_WhenBothTimesExist_ShouldBeFalse()
    {
        // Act
        var openingHours = new OpeningHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(20, 0));

        // Assert
        Assert.False(openingHours.IsClosed);
    }

    [Fact]
    public void IsClosed_WhenAnyTimeIsMissing_ShouldBeTrue()
    {
        // Assert
        Assert.True(new OpeningHours(DayOfWeek.Sunday, OpensAt: null, new TimeOnly(20, 0)).IsClosed);
        Assert.True(new OpeningHours(DayOfWeek.Sunday, new TimeOnly(8, 0), ClosesAt: null).IsClosed);
    }
}
