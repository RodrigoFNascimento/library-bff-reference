using Application.Reasons;
using Application.Repositories;
using Application.Services.LibraryCards;
using Domain.Members;
using FluentResults;
using NSubstitute;

namespace Application.Tests.Unit.Services;

public sealed class LibraryCardServiceTests
{
    private readonly IMemberRepository _memberRepository = Substitute.For<IMemberRepository>();

    [Fact]
    public async Task GetPrimaryCardAsync_WhenThereAreIneligibleCards_ShouldReturnFirstEligible()
    {
        // Arrange
        var expected = TestData.CreateCard();
        ConfigureCards(
            TestData.CreateCard() with { Status = LibraryCardStatus.Blocked },
            TestData.CreateCard() with { ExpiresOn = TestData.Today.AddDays(-1) },
            expected);

        // Act
        var result = await GetPrimaryCardAsync();

        // Assert
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public async Task GetPrimaryCardAsync_WhenNoCardIsEligible_ShouldReturnNotFound()
    {
        // Arrange
        ConfigureCards(TestData.CreateCard() with { IsDependent = true });

        // Act
        var result = await GetPrimaryCardAsync();

        // Assert
        Assert.IsType<ContentNotFoundError>(Assert.Single(result.Errors));
    }

    private void ConfigureCards(params IReadOnlyList<LibraryCard> cards) =>
        _memberRepository
            .GetLibraryCardsAsync(TestData.MemberId, Arg.Any<CancellationToken>())
            .Returns(Result.Ok(cards));

    private Task<Result<LibraryCard>> GetPrimaryCardAsync() =>
        new LibraryCardService(_memberRepository, TestData.CreateTimeProvider())
            .GetPrimaryCardAsync(TestData.MemberId, TestContext.Current.CancellationToken);
}
