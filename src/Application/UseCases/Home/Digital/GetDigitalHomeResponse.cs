using Domain.Loans;

namespace Application.UseCases.Home.Digital;

/// <summary>
/// Groups the home screen data of the digital collection.
/// </summary>
/// <param name="HolderName">Name of the primary card holder.</param>
/// <param name="CardNumber">Primary card number.</param>
/// <param name="Limit">Digital loan limit.</param>
/// <param name="Loans">Active loans sorted by expiration.</param>
public sealed record GetDigitalHomeResponse(
    string HolderName,
    string CardNumber,
    LoanLimit Limit,
    IReadOnlyList<DigitalLoan> Loans);
