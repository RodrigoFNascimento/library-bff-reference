using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Loans.V1.RenewLoan;

/// <summary>
/// Contains the renewal result.
/// </summary>
/// <param name="DueDate">New due date.</param>
/// <param name="RemainingRenewals">Renewals still allowed.</param>
public sealed record RenewLoanResponse(
    [property: JsonPropertyName("dueDate")]
    [property: Description("New due date.")]
    DateOnly DueDate,

    [property: JsonPropertyName("remainingRenewals")]
    [property: Description("Number of renewals still allowed.")]
    int RemainingRenewals);
