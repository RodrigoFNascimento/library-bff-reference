using Application.Repositories;
using Application.Services.LibraryCards;
using Application.UseCases.Home.Physical;
using Domain.Fines;
using Domain.Holds;
using Domain.Loans;
using FluentResults;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Application.Tests.Unit.UseCases;

public sealed class GetPhysicalHomeHandlerTests
{
    private readonly ICirculationRepository _circulationRepository = Substitute.For<ICirculationRepository>();
    private readonly IFineRepository _fineRepository = Substitute.For<IFineRepository>();
    private readonly ILibraryCardService _libraryCardService = Substitute.For<ILibraryCardService>();

    public GetPhysicalHomeHandlerTests()
    {
        IReadOnlyList<Loan> loans =
        [
            TestData.CreateLoan("on-time"),
            TestData.CreateLoan("overdue") with { DueDate = TestData.Today.AddDays(-2) }
        ];
        IReadOnlyList<Fine> fines = [new("m1", "Late return", 1.50m), new("m2", "Damage", 3m)];
        IReadOnlyList<Hold> holds = [new("r1", "Book", QueuePosition: 0, TestData.Today)];

        _libraryCardService
            .GetPrimaryCardAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(TestData.CreateCard()));
        _circulationRepository
            .GetLoansAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(loans));
        _circulationRepository
            .GetLoanLimitAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(new LoanLimit(5, 2)));
        _circulationRepository
            .GetHoldsAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(holds));
        _fineRepository
            .GetPendingFinesAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(fines));
    }

    [Fact]
    public async Task Handle_WhenAllSourcesRespond_ShouldAggregateData()
    {
        // Act
        var response = (await HandleAsync()).Value;

        // Assert
        Assert.Equal(["overdue", "on-time"], response.Loans.Select(loan => loan.LoanId));
        Assert.Equal(1m, response.Loans[0].EstimatedFine);
        Assert.False(response.Loans[0].CanBeRenewed);
        Assert.True(response.Loans[1].CanBeRenewed);
        Assert.Equal(4.50m, response.PendingFinesAmount);
        Assert.Single(response.Holds!);
    }

    [Fact]
    public async Task Handle_WhenHoldsAreUnavailable_ShouldReturnRemainingData()
    {
        // Arrange
        _circulationRepository
            .GetHoldsAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Fail<IReadOnlyList<Hold>>("unavailable"));

        // Act
        var response = (await HandleAsync()).Value;

        // Assert
        Assert.Null(response.Holds);
        Assert.Equal(2, response.Loans.Count);
    }

    [Fact]
    public async Task Handle_WhenFinesAreUnavailable_ShouldFail()
    {
        // Arrange
        _fineRepository
            .GetPendingFinesAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Fail<IReadOnlyList<Fine>>("unavailable"));

        // Act
        var result = await HandleAsync();

        // Assert
        Assert.Equal("unavailable", Assert.Single(result.Errors).Message);
    }

    private Task<Result<GetPhysicalHomeResponse>> HandleAsync() =>
        new GetPhysicalHomeHandler(
            _circulationRepository,
            _fineRepository,
            _libraryCardService,
            NullLogger<GetPhysicalHomeHandler>.Instance,
            TestData.CreateTimeProvider())
            .Handle(new GetPhysicalHomeRequest(TestData.MemberId), TestContext.Current.CancellationToken);
}
