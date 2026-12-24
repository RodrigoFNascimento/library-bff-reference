namespace Application.UseCases.Loans.RenewLoan;

/// <summary>
/// Contains the renewal result.
/// </summary>
/// <param name="DueDate">New due date.</param>
/// <param name="RemainingRenewals">Number of renewals still allowed.</param>
public sealed record RenewLoanResponse(DateOnly DueDate, int RemainingRenewals);
