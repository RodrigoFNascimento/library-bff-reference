using Domain.Loans;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Home.V1;

/// <summary>
/// Contains the loan limit shown on the home screens.
/// </summary>
public sealed record HomeLimitResponse
{
    /// <summary>
    /// Gets the maximum number.
    /// </summary>
    [Description("Maximum number of loans.")]
    [JsonPropertyName("maximum")]
    public required int Maximum { get; init; }

    /// <summary>
    /// Gets the number in use.
    /// </summary>
    [Description("Number of loans in use.")]
    [JsonPropertyName("inUse")]
    public required int InUse { get; init; }

    /// <summary>
    /// Gets the number available.
    /// </summary>
    [Description("Number of loans still available.")]
    [JsonPropertyName("available")]
    public required int Available { get; init; }

    /// <summary>
    /// Converts a loan limit to the HTTP contract.
    /// </summary>
    /// <param name="limit">Loan limit.</param>
    /// <returns>The HTTP contract.</returns>
    internal static HomeLimitResponse FromDomain(LoanLimit limit) =>
        new()
        {
            Maximum = limit.Maximum,
            InUse = limit.InUse,
            Available = limit.Available
        };
}
