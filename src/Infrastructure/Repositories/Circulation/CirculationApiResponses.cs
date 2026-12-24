using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.Circulation;

/// <summary>
/// Contains a loan received from the circulation API.
/// </summary>
/// <param name="LoanId">Loan identifier.</param>
/// <param name="Title">Book title.</param>
/// <param name="Author">Book author.</param>
/// <param name="DueDate">Due date.</param>
/// <param name="RenewalCount">Number of renewals.</param>
/// <param name="IsReservedByAnotherMember">Indicates whether another member is waiting for the book.</param>
internal sealed record LoanApiResponse(
    [property: JsonPropertyName("loanId")]
    string LoanId,

    [property: JsonPropertyName("title")]
    string Title,

    [property: JsonPropertyName("author")]
    string Author,

    [property: JsonPropertyName("dueDate")]
    DateOnly DueDate,

    [property: JsonPropertyName("renewalCount")]
    int RenewalCount,

    [property: JsonPropertyName("isReserved")]
    bool IsReservedByAnotherMember);

/// <summary>
/// Contains a hold received from the circulation API.
/// </summary>
/// <param name="HoldId">Hold identifier.</param>
/// <param name="Title">Book title.</param>
/// <param name="QueuePosition">Queue position.</param>
/// <param name="PickupDeadline">Pickup deadline, if any.</param>
internal sealed record HoldApiResponse(
    [property: JsonPropertyName("holdId")]
    string HoldId,

    [property: JsonPropertyName("title")]
    string Title,

    [property: JsonPropertyName("queuePosition")]
    int QueuePosition,

    [property: JsonPropertyName("pickupDeadline")]
    DateOnly? PickupDeadline = null);

/// <summary>
/// Contains a checkout received from the circulation API.
/// </summary>
/// <param name="CheckoutId">Checkout identifier.</param>
/// <param name="Status">Status: <c>approved</c>, <c>pending_pin</c>, or <c>denied</c>.</param>
internal sealed record CheckoutApiResponse(
    [property: JsonPropertyName("checkoutId")]
    string CheckoutId,

    [property: JsonPropertyName("status")]
    string Status);
