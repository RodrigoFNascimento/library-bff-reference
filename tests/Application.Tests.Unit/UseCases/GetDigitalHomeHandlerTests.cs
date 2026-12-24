using Application.Repositories;
using Application.Services.LibraryCards;
using Application.UseCases.Home.Digital;
using Domain.Loans;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.UseCases;

public sealed class GetDigitalHomeHandlerTests
{
    [Fact]
    public async Task Handle_WhenLoansHaveExpired_ShouldReturnActiveOnesByExpiration()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var repository = Substitute.For<IDigitalLibraryRepository>();
        var libraryCardService = Substitute.For<ILibraryCardService>();
        IReadOnlyList<DigitalLoan> loans =
        [
            new("next-week", "Title", "Author", TestData.Today.AddDays(7), "EPUB"),
            new("last-day", "Title", "Author", TestData.Today, "EPUB"),
            new("expired", "Title", "Author", TestData.Today.AddDays(-1), "PDF")
        ];

        libraryCardService
            .GetPrimaryCardAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(TestData.CreateCard()));
        repository
            .GetLoansAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(loans));
        repository
            .GetLoanLimitAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(new LoanLimit(3, 1)));

        var sut = new GetDigitalHomeHandler(repository, libraryCardService, TestData.CreateTimeProvider());

        // Act
        var result = await sut.Handle(new GetDigitalHomeRequest(TestData.MemberId), cancellationToken);

        // Assert
        Assert.Equal(["last-day", "next-week"], result.Value.Loans.Select(loan => loan.LoanId));
    }
}
