using System.Text.Json.Serialization;

namespace Infrastructure.Repositories.DigitalLibrary;

/// <summary>
/// Contains a loan received from the digital collection API.
/// </summary>
/// <param name="LoanId">Loan identifier.</param>
/// <param name="Title">Book title.</param>
/// <param name="Author">Book author.</param>
/// <param name="ExpiresOn">Last day of access.</param>
/// <param name="Format">File format.</param>
internal sealed record DigitalLoanApiResponse(
    [property: JsonPropertyName("loanId")]
    string LoanId,

    [property: JsonPropertyName("title")]
    string Title,

    [property: JsonPropertyName("author")]
    string Author,

    [property: JsonPropertyName("expiryDate")]
    DateOnly ExpiresOn,

    [property: JsonPropertyName("format")]
    string Format);
