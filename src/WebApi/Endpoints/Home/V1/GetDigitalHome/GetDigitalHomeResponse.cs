using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WebApi.Endpoints.Home.V1.GetDigitalHome;

/// <summary>
/// Groups the home screen data of the digital collection.
/// </summary>
public sealed record GetDigitalHomeResponse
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
    [Description("Active loans sorted by last day of access.")]
    [JsonPropertyName("loans")]
    public required IReadOnlyList<GetDigitalHomeLoanResponse> Loans { get; init; }
}

/// <summary>
/// Contains a digital loan shown on the home screen.
/// </summary>
public sealed record GetDigitalHomeLoanResponse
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
    /// Gets the last day of access.
    /// </summary>
    [Description("Last day of access.")]
    [JsonPropertyName("expiresOn")]
    public required DateOnly ExpiresOn { get; init; }

    /// <summary>
    /// Gets the file format.
    /// </summary>
    [Description("File format.")]
    [JsonPropertyName("format")]
    public required string Format { get; init; }
}
