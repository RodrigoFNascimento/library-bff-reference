namespace Domain.Members;

/// <summary>
/// Models a library card issued to a member.
/// </summary>
/// <param name="Number">Card number.</param>
/// <param name="HolderName">Holder name.</param>
/// <param name="Status">Card status.</param>
/// <param name="IsDependent">Indicates whether the card belongs to a dependent of the member.</param>
/// <param name="ExpiresOn">Last day of validity.</param>
public sealed record LibraryCard(
    string Number,
    string HolderName,
    LibraryCardStatus Status,
    bool IsDependent,
    DateOnly ExpiresOn)
{
    /// <summary>
    /// Determines whether the card can be the member's primary card.
    /// </summary>
    /// <param name="today">Reference date.</param>
    /// <returns>
    /// <see langword="true"/> if the card is active, valid, and belongs to the account holder;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool IsEligibleToBePrimary(DateOnly today) =>
        Status == LibraryCardStatus.Active
        && !IsDependent
        && ExpiresOn >= today;
}
