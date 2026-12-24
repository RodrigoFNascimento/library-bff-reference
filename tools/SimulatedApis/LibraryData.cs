using System.Collections.Concurrent;

namespace SimulatedApis;

/// <summary>
/// Stores the fictional data of the simulated APIs.
/// </summary>
public sealed class LibraryData
{
    /// <summary>
    /// Client identifier accepted for the application.
    /// </summary>
    public const string ClientId = "library-bff";

    /// <summary>
    /// Secret accepted for the application.
    /// </summary>
    public const string ClientSecret = "development-only";

    /// <summary>
    /// Maximum number of physical loans.
    /// </summary>
    public const int MaximumLoans = 5;

    /// <summary>
    /// Current date in UTC, the time zone that the BFF uses in development.
    /// </summary>
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>
    /// Initializes the data with due dates relative to the current date.
    /// </summary>
    public LibraryData()
    {
        var today = Today;

        Members =
        [
            new("1001", "ana", "reading123", "Ana Example", "1234",
            [
                new("LIB-000101", "Ana Example", "canceled", false, today.AddYears(-1)),
                new("LIB-000102", "Ana Example", "active", false, today.AddYears(2)),
                new("LIB-000103", "Leo Example", "active", true, today.AddYears(2))
            ]),
            new("1002", "bruno", "reading123", "Bruno Example", "4321",
            [
                new("LIB-000201", "Bruno Example", "active", false, today.AddYears(1))
            ]),
            new("1003", "carla", "reading123", "Carla Example", "9999",
            [
                new("LIB-000301", "Carla Example", "blocked", false, today.AddYears(1))
            ]),
            new("1004", "diego", "reading123", "Diego Example", "2468",
            [
                new("LIB-000401", "Diego Example", "active", false, today.AddYears(1))
            ])
        ];

        Loans = new(new Dictionary<string, SimulatedLoan>
        {
            ["loan-1"] = new("loan-1", "1001", "Pride and Prejudice", "Jane Austen", today.AddDays(5), 0, false),
            ["loan-2"] = new("loan-2", "1001", "Frankenstein", "Mary Shelley", today.AddDays(-6), 0, false),
            ["loan-3"] = new("loan-3", "1001", "Dracula", "Bram Stoker", today.AddDays(9), 1, true),
            ["loan-4"] = new("loan-4", "1002", "Moby-Dick", "Herman Melville", today.AddDays(3), 2, false)
        });
    }

    /// <summary>
    /// Registered members.
    /// </summary>
    public IReadOnlyList<SimulatedMember> Members { get; }

    /// <summary>
    /// Open loans.
    /// </summary>
    public ConcurrentDictionary<string, SimulatedLoan> Loans { get; }

    /// <summary>
    /// Checkouts.
    /// </summary>
    public ConcurrentDictionary<string, SimulatedCheckout> Checkouts { get; } = new();

    /// <summary>
    /// Checkouts already created, by idempotency key.
    /// </summary>
    public Dictionary<(string MemberId, string Key), string> CheckoutsByIdempotencyKey { get; } = [];

    /// <summary>
    /// Books available for loan.
    /// </summary>
    public IReadOnlyDictionary<string, SimulatedBook> Books { get; } = new Dictionary<string, SimulatedBook>
    {
        ["common-book"] = new("Persuasion", "Jane Austen", CheckoutStatus: "approved"),
        ["rare-book"] = new("Middlemarch", "George Eliot", CheckoutStatus: "pending_pin"),
        ["reference-work"] = new("General Encyclopedia", "Various authors", CheckoutStatus: "denied")
    };

    /// <summary>
    /// Records the loan of an approved book.
    /// </summary>
    /// <param name="memberId">Member identifier.</param>
    /// <param name="bookId">Book identifier.</param>
    public void AddLoan(string memberId, string bookId)
    {
        var loanId = $"loan-{Guid.NewGuid():N}";
        var book = Books[bookId];
        var dueDate = Today.AddDays(14);
        Loans[loanId] = new SimulatedLoan(loanId, memberId, book.Title, book.Author, dueDate, 0, false);
    }
}

/// <summary>
/// Models a fictional member.
/// </summary>
public sealed record SimulatedMember(
    string Id,
    string Username,
    string Password,
    string Name,
    string Pin,
    IReadOnlyList<SimulatedCard> Cards);

/// <summary>
/// Models a fictional card.
/// </summary>
public sealed record SimulatedCard(
    string Number,
    string HolderName,
    string Status,
    bool IsDependent,
    DateOnly ExpiresOn);

/// <summary>
/// Models a fictional loan.
/// </summary>
public sealed record SimulatedLoan(
    string Id,
    string MemberId,
    string Title,
    string Author,
    DateOnly DueDate,
    int RenewalCount,
    bool IsReserved);

/// <summary>
/// Models a fictional book and the status its checkout receives.
/// </summary>
public sealed record SimulatedBook(string Title, string Author, string CheckoutStatus);

/// <summary>
/// Models a fictional checkout.
/// </summary>
public sealed record SimulatedCheckout(string MemberId, string BookId, string Status);
