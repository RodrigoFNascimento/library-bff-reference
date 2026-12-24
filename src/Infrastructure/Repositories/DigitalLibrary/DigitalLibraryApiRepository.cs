using Application.Repositories;
using Domain.Loans;
using FluentResults;
using Infrastructure.ExternalApis;

namespace Infrastructure.Repositories.DigitalLibrary;

/// <summary>
/// Accesses the digital collection API.
/// </summary>
internal sealed class DigitalLibraryApiRepository : DownstreamApiRepository, IDigitalLibraryRepository
{
    public DigitalLibraryApiRepository(HttpClient httpClient)
        : base(httpClient, "Digital collection API")
    {
    }

    public async Task<Result<IReadOnlyList<DigitalLoan>>> GetLoansAsync(
        string memberId,
        CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<IReadOnlyList<DigitalLoanApiResponse>>(
            $"members/{Segment(memberId)}/loans",
            cancellationToken);

        return getResult.Map<IReadOnlyList<DigitalLoan>>(loans =>
        [
            .. loans.Select(loan => new DigitalLoan(
                loan.LoanId,
                loan.Title,
                loan.Author,
                loan.ExpiresOn,
                loan.Format))
        ]);
    }

    public async Task<Result<LoanLimit>> GetLoanLimitAsync(string memberId, CancellationToken cancellationToken)
    {
        var getResult = await GetAsync<LoanLimitApiResponse>(
            $"members/{Segment(memberId)}/limit",
            cancellationToken);

        return getResult.Map(limit => limit.ToDomain());
    }
}
