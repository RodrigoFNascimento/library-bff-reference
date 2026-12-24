using Application.Reasons;
using Application.Repositories;
using Application.UseCases.Checkouts.ConfirmCheckout;
using Application.UseCases.Checkouts.CreateCheckout;
using Application.UseCases.Checkouts.GetCheckout;
using Domain.Checkouts;
using Domain.Loans;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.UseCases;

public sealed class CheckoutHandlersTests
{
    private readonly ICirculationRepository _circulationRepository = Substitute.For<ICirculationRepository>();

    [Fact]
    public async Task HandleCreate_WhenLimitIsAvailable_ShouldCreateCheckout()
    {
        // Arrange
        ConfigureLimit(new LoanLimit(5, 4));
        _circulationRepository
            .CreateCheckoutAsync(TestData.MemberId, "book", Arg.Any<CancellationToken>())
            .Returns(Result.Ok(new Checkout("checkout-1", CheckoutStatus.PinRequired)));

        // Act
        var result = await CreateAsync();

        // Assert
        Assert.Equal(new CreateCheckoutResponse("checkout-1", CheckoutStatus.PinRequired), result.Value);
    }

    [Fact]
    public async Task HandleCreate_WhenLimitIsReached_ShouldNotCreateCheckout()
    {
        // Arrange
        ConfigureLimit(new LoanLimit(5, 5));

        // Act
        var result = await CreateAsync();

        // Assert
        Assert.IsType<BusinessError>(Assert.Single(result.Errors));
        await _circulationRepository.DidNotReceiveWithAnyArgs()
            .CreateCheckoutAsync(default!, default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task HandleGet_WhenCheckoutExists_ShouldReturnItsStatus()
    {
        // Arrange
        ConfigureCheckout(CheckoutStatus.Approved);

        // Act
        var result = await new GetCheckoutHandler(_circulationRepository).Handle(
            new GetCheckoutRequest(TestData.MemberId, "checkout-1"),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(new GetCheckoutResponse("checkout-1", CheckoutStatus.Approved), result.Value);
    }

    [Fact]
    public async Task HandleConfirm_WhenPinIsPending_ShouldConfirm()
    {
        // Arrange
        ConfigureCheckout(CheckoutStatus.PinRequired);
        _circulationRepository
            .ConfirmCheckoutAsync(TestData.MemberId, "checkout-1", Arg.Any<CancellationToken>())
            .Returns(Result.Ok());

        // Act
        var result = await ConfirmAsync();

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task HandleConfirm_WhenPinIsNotPending_ShouldNotConfirm()
    {
        // Arrange
        ConfigureCheckout(CheckoutStatus.Denied);

        // Act
        var result = await ConfirmAsync();

        // Assert
        Assert.IsType<BusinessError>(Assert.Single(result.Errors));
        await _circulationRepository.DidNotReceiveWithAnyArgs()
            .ConfirmCheckoutAsync(default!, default!, TestContext.Current.CancellationToken);
    }

    private void ConfigureLimit(LoanLimit limit) =>
        _circulationRepository
            .GetLoanLimitAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(limit));

    private void ConfigureCheckout(CheckoutStatus status) =>
        _circulationRepository
            .GetCheckoutAsync(TestData.MemberId, "checkout-1", Arg.Any<CancellationToken>())
            .Returns(Result.Ok(new Checkout("checkout-1", status)));

    private Task<Result<CreateCheckoutResponse>> CreateAsync() =>
        new CreateCheckoutHandler(_circulationRepository).Handle(
            new CreateCheckoutRequest(TestData.MemberId, "book"),
            TestContext.Current.CancellationToken);

    private Task<Result> ConfirmAsync() =>
        new ConfirmCheckoutHandler(_circulationRepository).Handle(
            new ConfirmCheckoutRequest(TestData.MemberId, "checkout-1", "1234"),
            TestContext.Current.CancellationToken);
}
