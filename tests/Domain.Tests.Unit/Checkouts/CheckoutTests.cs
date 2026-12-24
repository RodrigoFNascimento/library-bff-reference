using Domain.Checkouts;

namespace Domain.Tests.Unit.Checkouts;

public sealed class CheckoutTests
{
    [Theory]
    [InlineData(CheckoutStatus.Approved, false)]
    [InlineData(CheckoutStatus.PinRequired, true)]
    [InlineData(CheckoutStatus.Denied, false)]
    public void IsAwaitingPin_WhenEvaluated_ShouldRequirePendingPin(CheckoutStatus status, bool expected)
    {
        // Act
        var isAwaitingPin = new Checkout("checkout-1", status).IsAwaitingPin;

        // Assert
        Assert.Equal(expected, isAwaitingPin);
    }
}
