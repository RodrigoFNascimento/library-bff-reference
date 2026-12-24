using Application.Behaviors;
using Application.Reasons.Security;
using Application.Services.PinValidation;
using Application.UseCases.Checkouts.ConfirmCheckout;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.Behaviors;

public sealed class RequiresPinBehaviorTests
{
    private readonly IPinValidationService _pinValidationService = Substitute.For<IPinValidationService>();
    private bool _wasNextCalled;

    [Fact]
    public async Task Handle_WhenPinIsValid_ShouldContinue()
    {
        // Arrange
        ConfigureValidation(Result.Ok());

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(_wasNextCalled);
    }

    [Fact]
    public async Task Handle_WhenPinIsInvalid_ShouldStopWithOriginalError()
    {
        // Arrange
        ConfigureValidation(new SecurityError("Invalid PIN.", SecurityFailures.InvalidPin));

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.Equal(SecurityFailures.InvalidPin, Assert.IsType<SecurityError>(Assert.Single(result.Errors)).FailureCode);
        Assert.False(_wasNextCalled);
    }

    private void ConfigureValidation(Result result) =>
        _pinValidationService
            .ValidateAsync(TestData.MemberId, "1234", Arg.Any<CancellationToken>())
            .Returns(result);

    private Task<Result> HandleAsync() =>
        new RequiresPinBehavior<ConfirmCheckoutRequest, Result>(_pinValidationService).Handle(
            new ConfirmCheckoutRequest(TestData.MemberId, "checkout-1", "1234"),
            _ =>
            {
                _wasNextCalled = true;
                return Task.FromResult(Result.Ok());
            },
            TestContext.Current.CancellationToken);
}
