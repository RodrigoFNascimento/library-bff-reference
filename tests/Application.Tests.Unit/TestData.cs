using Application.Models.Identity;
using Bogus;
using Domain.Loans;
using Domain.Members;
using Microsoft.Extensions.Time.Testing;

namespace Application.Tests.Unit;

/// <summary>
/// Creates valid data, so that each test provides only what is relevant to it.
/// </summary>
internal static class TestData
{
    public const string MemberId = "1001";

    private static readonly Faker _faker = new("en");

    public static DateOnly Today { get; } = new(year: 2026, month: 3, day: 10);

    public static FakeTimeProvider CreateTimeProvider() =>
        new(new DateTimeOffset(Today, new TimeOnly(12, 0), TimeSpan.Zero));

    public static AuthenticatedSession CreateSession() =>
        new("session-1", new AuthenticatedMember(MemberId, "Ana"), "refresh-token");

    public static LibraryCard CreateCard() =>
        new(
            _faker.Random.ReplaceNumbers("LIB-######"),
            _faker.Name.FullName(),
            LibraryCardStatus.Active,
            IsDependent: false,
            Today.AddYears(1));

    public static Loan CreateLoan(string loanId = "loan-1") =>
        new(
            loanId,
            _faker.Commerce.ProductName(),
            _faker.Name.FullName(),
            Today.AddDays(5),
            RenewalCount: 0,
            IsReservedByAnotherMember: false);
}
