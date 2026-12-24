namespace Domain.Members;

/// <summary>
/// Defines the status of a library card.
/// </summary>
public enum LibraryCardStatus
{
    /// <summary>
    /// Card cleared for use.
    /// </summary>
    Active,

    /// <summary>
    /// Card temporarily suspended.
    /// </summary>
    Blocked,

    /// <summary>
    /// Card closed.
    /// </summary>
    Canceled
}
