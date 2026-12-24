using Domain.Checkouts;
using FluentResults;

namespace Infrastructure.Repositories.Circulation;

/// <summary>
/// Converts the checkouts of the circulation API to the domain.
/// </summary>
internal static class CheckoutMapper
{
    /// <summary>
    /// Converts a checkout, refusing unknown statuses.
    /// </summary>
    /// <param name="source">Received checkout.</param>
    /// <returns>The checkout, or a failure when the status is unknown.</returns>
    public static Result<Checkout> ToDomain(CheckoutApiResponse source)
    {
        CheckoutStatus? status = source.Status switch
        {
            "approved" => CheckoutStatus.Approved,
            "pending_pin" => CheckoutStatus.PinRequired,
            "denied" => CheckoutStatus.Denied,
            _ => null
        };

        return status is null
            ? new Error("The circulation API returned an unknown checkout status.")
                .WithMetadata("checkout_status", source.Status)
            : new Checkout(source.CheckoutId, status.Value);
    }
}
