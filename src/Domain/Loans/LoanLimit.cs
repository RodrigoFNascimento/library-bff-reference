namespace Domain.Loans;

/// <summary>
/// Models a member's limit of simultaneous loans.
/// </summary>
/// <param name="Maximum">Maximum number allowed.</param>
/// <param name="InUse">Number in use.</param>
public sealed record LoanLimit(int Maximum, int InUse)
{
    /// <summary>
    /// Gets how many more loans can be made, never negative.
    /// </summary>
    public int Available => Math.Max(Maximum - InUse, 0);
}
