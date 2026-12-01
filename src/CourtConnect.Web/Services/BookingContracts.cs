using CourtConnect.Web.Models;
namespace CourtConnect.Web.Services;

// Implemented by BookingService (owner C), registered in Program.cs.
// Controllers obtain authenticatedUserId from the cookie, never from a form.
public interface IBookingService
{
    Task<Booking> CreateAsync(int authenticatedUserId, int facilitySlotId, CancellationToken ct = default);
    Task CancelAsync(int authenticatedUserId, int bookingId, CancellationToken ct = default);
    Task ExpireHoldsAsync(CancellationToken ct = default);
}

// D only calls after verifying provider signature and successful payment event type.
// Payment + event + booking/allocation mutations must share one database transaction.
public interface IPaymentConfirmationService
{
    Task ConfirmVerifiedPaymentAsync(string providerEventId, string providerReference,
        decimal verifiedAmount, string verifiedCurrency, CancellationToken ct = default);
}
