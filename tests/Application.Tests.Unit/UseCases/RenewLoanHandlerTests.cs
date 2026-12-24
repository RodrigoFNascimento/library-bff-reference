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

    private Task<Result<RenewLoanResponse>> HandleAsync(string loanId) =>
        new RenewLoanHandler(_circulationRepository, TestData.CreateTimeProvider()).Handle(
            new RenewLoanRequest(TestData.MemberId, loanId, "1234"),
            TestContext.Current.CancellationToken);
}
