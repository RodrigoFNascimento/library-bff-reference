namespace Domain.Fines;

/// <summary>
/// Models a fine pending payment.
/// </summary>
/// <param name="FineId">Fine identifier.</param>
/// <param name="Description">Reason for the charge.</param>
/// <param name="Amount">Amount due.</param>
public sealed record Fine(string FineId, string Description, decimal Amount);
