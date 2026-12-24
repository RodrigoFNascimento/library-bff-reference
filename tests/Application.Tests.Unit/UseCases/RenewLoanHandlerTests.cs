using Application.Reasons;
using Application.Repositories;
using Application.UseCases.Loans.RenewLoan;
using Domain.Loans;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.UseCases;

public sealed class RenewLoanHandlerTests
{
    private readonly ICirculationRepository _circulationRepository = Substitute.For<ICirculationRepository>();

    [Fact]
    public async Task Handle_WhenRenewalIsAllowed_ShouldPersistNewDueDate()
    {
        // Arrange
        var loan = TestData.CreateLoan() with { RenewalCount = 1 };
        var expectedDueDate = loan.DueDate.AddDays(Loan.RenewalPeriodInDays);
        ConfigureLoans(loan);
        _circulationRepository
            .RenewLoanAsync(TestData.MemberId, loan.LoanId, expectedDueDate, Arg.Any<CancellationToken>())
            .Returns(Result.Ok());

        // Act
        var result = await HandleAsync(loan.LoanId);

        // Assert
        Assert.Equal(new RenewLoanResponse(expectedDueDate, RemainingRenewals: 0), result.Value);
    }

    [Fact]
    public async Task Handle_WhenRenewalIsRefused_ShouldNotPersist()
    {
        // Arrange
        var loan = TestData.CreateLoan() with { IsReservedByAnotherMember = true };
        ConfigureLoans(loan);

        // Act
        var result = await HandleAsync(loan.LoanId);

        // Assert
        Assert.Equal(
            "The book is on hold for another member.",
            Assert.IsType<BusinessError>(Assert.Single(result.Errors)).Message);
        await _circulationRepository.DidNotReceiveWithAnyArgs()
            .RenewLoanAsync(default!, default!, default, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Handle_WhenRenewalIsRepeated_ShouldReturnTheSameResultWithoutRenewingAgain()
    {
        // Arrange
        // After the renewal, the loan is at the limit, which must not refuse the repeated request.
        var previousDueDate = TestData.CreateLoan().DueDate;
        var renewedDueDate = previousDueDate.AddDays(Loan.RenewalPeriodInDays);
        ConfigureLoans(TestData.CreateLoan() with
        {
            DueDate = renewedDueDate,
            RenewalCount = Loan.MaximumRenewals
        });

        // Act
        var result = await HandleAsync("loan-1", currentDueDate: previousDueDate);

        // Assert
        Assert.Equal(new RenewLoanResponse(renewedDueDate, RemainingRenewals: 0), result.Value);
        await _circulationRepository.DidNotReceiveWithAnyArgs()
            .RenewLoanAsync(default!, default!, default, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Handle_WhenDueDateHasChanged_ShouldNotPersist()
    {
        // Arrange
        var loan = TestData.CreateLoan();
        ConfigureLoans(loan);

        // Act
        var result = await HandleAsync(loan.LoanId, currentDueDate: loan.DueDate.AddDays(-1));

        // Assert
        Assert.Equal(
            "The due date of this loan has changed. Check it before renewing.",
            Assert.IsType<BusinessError>(Assert.Single(result.Errors)).Message);
        await _circulationRepository.DidNotReceiveWithAnyArgs()
            .RenewLoanAsync(default!, default!, default, TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData(-14, true)]
    [InlineData(14, false)]
    public async Task Handle_WhenLoanIsDueToday_ShouldUseTheDateOfTheTimeZone(int offsetInHours, bool isAllowed)
    {
        // Arrange
        // At noon UTC, it is still the previous day in one time zone and already the next day in the other.
        var timeProvider = TestData.CreateTimeProvider();
        timeProvider.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone(
            id: "test",
            baseUtcOffset: TimeSpan.FromHours(offsetInHours),
            displayName: null,
            standardDisplayName: null));
        var loan = TestData.CreateLoan() with { DueDate = TestData.Today };
        ConfigureLoans(loan);
        _circulationRepository
            .RenewLoanAsync(default!, default!, default, TestContext.Current.CancellationToken)
            .ReturnsForAnyArgs(Result.Ok());

        // Act
        var result = await HandleAsync(loan.LoanId, timeProvider, currentDueDate: loan.DueDate);

        // Assert
        Assert.Equal(isAllowed, result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenLoanDoesNotBelongToMember_ShouldReturnNotFound()
    {
        // Arrange
        ConfigureLoans(TestData.CreateLoan());

        // Act
        var result = await HandleAsync("other-member-loan");

        // Assert
        Assert.IsType<ContentNotFoundError>(Assert.Single(result.Errors));
    }

    private void ConfigureLoans(params IReadOnlyList<Loan> loans) =>
        _circulationRepository
            .GetLoansAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(loans));

    private Task<Result<RenewLoanResponse>> HandleAsync(
        string loanId,
        TimeProvider? timeProvider = null,
        DateOnly? currentDueDate = null) =>
        new RenewLoanHandler(_circulationRepository, timeProvider ?? TestData.CreateTimeProvider()).Handle(
            new RenewLoanRequest(
                TestData.MemberId,
                loanId,
                currentDueDate ?? TestData.CreateLoan().DueDate,
                "1234"),
            TestContext.Current.CancellationToken);
}
