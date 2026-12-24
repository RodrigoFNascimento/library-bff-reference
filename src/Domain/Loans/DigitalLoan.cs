namespace Domain.Loans;

/// <summary>
/// Models the loan of a digital book, returned automatically when it expires.
/// </summary>
/// <param name="LoanId">Loan identifier.</param>
/// <param name="Title">Book title.</param>
/// <param name="Author">Book author.</param>
/// <param name="ExpiresOn">Last day of access.</param>
/// <param name="Format">File format, such as EPUB or PDF.</param>
public sealed record DigitalLoan(
    string LoanId,
    string Title,
    string Author,
    DateOnly ExpiresOn,
    string Format)
{
    /// <summary>
    /// Checks whether access to the book is still allowed.
    /// </summary>
    /// <param name="today">Reference date.</param>
    /// <returns><see langword="true"/> if access is allowed; otherwise, <see langword="false"/>.</returns>
    public bool IsActive(DateOnly today) => ExpiresOn >= today;
}
