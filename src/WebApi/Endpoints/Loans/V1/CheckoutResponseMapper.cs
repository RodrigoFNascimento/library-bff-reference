using Domain.Checkouts;

namespace WebApi.Endpoints.Loans.V1;

/// <summary>
/// Converts checkouts to the HTTP contract.
/// </summary>
internal static class CheckoutResponseMapper
{
    /// <summary>
    /// Converts a checkout.
    /// </summary>
    /// <param name="checkoutId">Checkout identifier.</param>
    /// <param name="status">Checkout status.</param>
    /// <returns>The HTTP contract.</returns>
    public static CheckoutResponse Map(string checkoutId, CheckoutStatus status) =>
        new(checkoutId, MapStatus(status));

    private static string MapStatus(CheckoutStatus status) => status switch
    {
        CheckoutStatus.Approved => "approved",
        CheckoutStatus.PinRequired => "pin-required",
        CheckoutStatus.Denied => "denied",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown status.")
    };
}
