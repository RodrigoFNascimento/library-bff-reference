using Domain.Loans;
using System.Text.Json.Serialization;

namespace Infrastructure.Repositories;

/// <summary>
/// Contains the loan limit received from the collection APIs.
/// </summary>
/// <param name="Maximum">Maximum number.</param>
/// <param name="InUse">Number in use.</param>
internal sealed record LoanLimitApiResponse(
    [property: JsonPropertyName("maximum")]
    int Maximum,

    [property: JsonPropertyName("inUse")]
    int InUse)
{
    /// <summary>
    /// Converts the limit to the domain.
    /// </summary>
    /// <returns>The domain limit.</returns>
    public LoanLimit ToDomain() => new(Maximum, InUse);
}
