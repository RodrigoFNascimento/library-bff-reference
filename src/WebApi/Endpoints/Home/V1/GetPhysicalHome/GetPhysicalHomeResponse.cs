using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Home.V1.GetPhysicalHome;

/// <summary>
/// Groups the home screen data of the physical collection.
/// </summary>
public sealed record GetPhysicalHomeResponse
{
    /// <summary>
    /// Gets the card holder name.
    /// </summary>
    [Description("Name of the primary card holder.")]
    [JsonPropertyName("holderName")]
    public required string HolderName { get; init; }

    /// <summary>
    /// Gets the card number.
    /// </summary>
    [Description("Primary card number.")]
    [JsonPropertyName("cardNumber")]
    public required string CardNumber { get; init; }

    /// <summary>
    /// Gets the loan limit.
    /// </summary>
    [Description("Limit of simultaneous loans.")]
    [JsonPropertyName("limit")]
    public required HomeLimitResponse Limit { get; init; }

    /// <summary>
    /// Gets the loans.
    /// </summary>
    [Description("Loans sorted by due date.")]
    [JsonPropertyName("loans")]
    public required IReadOnlyList<GetPhysicalHomeLoanResponse> Loans { get; init; }

    /// <summary>
    /// Gets the total of pending fines.
    /// </summary>
    [Description("Total of pending fines.")]
    [JsonPropertyName("pendingFinesAmount")]
    public required decimal PendingFinesAmount { get; init; }

    /// <summary>
    /// Gets the holds.
    /// </summary>
    [Description("Holds. Omitted when the query is unavailable.")]
    [JsonPropertyName("holds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<GetPhysicalHomeHoldResponse>? Holds { get; init; }

    /// <summary>
    /// Gets the sections that could not be queried.
    /// </summary>
    [Description("Names of the optional sections that could not be queried.")]
    [JsonPropertyName("unavailableSections")]
    public required IReadOnlyList<string> UnavailableSections { get; init; }
}

/// <summary>
/// Contains a physical loan shown on the home screen.
/// </summary>
public sealed record GetPhysicalHomeLoanResponse
{
    /// <summary>
    /// Gets the loan identifier.
    /// </summary>
    [Description("Loan identifier.")]
    [JsonPropertyName("loanId")]
    public required string LoanId { get; init; }

    /// <summary>
    /// Gets the book title.
    /// </summary>
    [Description("Book title.")]
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>
    /// Gets the book author.
    /// </summary>
    [Description("Book author.")]
    [JsonPropertyName("author")]
    public required string Author { get; init; }

    /// <summary>
    /// Gets the loan due date.
    /// </summary>
    [Description("Due date.")]
    [JsonPropertyName("dueDate")]
    public required DateOnly DueDate { get; init; }

    /// <summary>
    /// Gets whether the loan is overdue.
    /// </summary>
    [Description("Indicates whether the return is overdue.")]
    [JsonPropertyName("overdue")]
    public required bool IsOverdue { get; init; }

    /// <summary>
    /// Gets whether renewal is allowed.
    /// </summary>
    [Description("Indicates whether the loan can be renewed.")]
    [JsonPropertyName("renewable")]
    public required bool CanBeRenewed { get; init; }

    /// <summary>
    /// Gets the accrued fine.
    /// </summary>
    [Description("Fine accrued to date.")]
    [JsonPropertyName("estimatedFine")]
    public required decimal EstimatedFine { get; init; }
}

/// <summary>
/// Contains a hold shown on the home screen.
/// </summary>
public sealed record GetPhysicalHomeHoldResponse
{
    /// <summary>
    /// Gets the hold identifier.
    /// </summary>
    [Description("Hold identifier.")]
    [JsonPropertyName("holdId")]
    public required string HoldId { get; init; }

    /// <summary>
    /// Gets the book title.
    /// </summary>
    [Description("Book title.")]
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>
    /// Gets whether the book can be picked up.
    /// </summary>
    [Description("Indicates whether the book can already be picked up.")]
    [JsonPropertyName("readyForPickup")]
    public required bool IsReadyForPickup { get; init; }

    /// <summary>
    /// Gets the queue position.
    /// </summary>
    [Description("Queue position; zero when the book is awaiting pickup.")]
    [JsonPropertyName("queuePosition")]
    public required int QueuePosition { get; init; }

    /// <summary>
    /// Gets the pickup deadline.
    /// </summary>
    [Description("Last day for pickup, omitted until available.")]
    [JsonPropertyName("pickupDeadline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? PickupDeadline { get; init; }
}
