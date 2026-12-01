using System.Data;
using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Services;

// Owner C. All reservation mutations use SERIALIZABLE transactions and database indexes.
// B must apply the same transaction discipline when blocking or disabling facilities.
public class BookingService(ApplicationDbContext db, BookingPolicy policy) : IBookingService, IPaymentConfirmationService
{
    private async Task<T> TransactionAsync<T>(Func<Task<T>> action, CancellationToken ct)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
                var result = await action();
                await db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
                return result;
            }
            catch (Exception ex) when (IsConflict(ex))
            {
                db.ChangeTracker.Clear();
                if (attempt >= 2) throw new BookingException("The record changed while you were working. Refresh and try again.");
                await Task.Delay(40 * (attempt + 1), ct);
            }
        }
    }

    private static bool IsConflict(Exception ex) => ex is DbUpdateConcurrencyException
        || ex is SqlException sql && sql.Number is 1205 or 2601 or 2627
        || ex.InnerException is SqlException inner && inner.Number is 1205 or 2601 or 2627;

    private async Task<User> RequireMemberAsync(int id, CancellationToken ct)
    {
        var user = await db.UserRecords.SingleOrDefaultAsync(u => u.Id == id, ct);
        if (user is null || user.Role != Roles.Member || !user.IsActive || !user.EmailVerified)
            throw new BookingException("An active account with a verified email is required.");
        return user;
    }

    private async Task<(Facility Facility, FacilitySlot Slot)> LoadSlotAsync(int id, CancellationToken ct)
    {
        var facilityId = await db.FacilitySlotRecords.AsNoTracking().Where(s => s.Id == id).Select(s => (int?)s.FacilityId).SingleOrDefaultAsync(ct);
        if (facilityId is null) throw new BookingException("This time slot no longer exists.");
        var facility = await db.FacilityRecords.SingleAsync(f => f.Id == facilityId, ct);
        var slot = await db.FacilitySlotRecords.SingleAsync(s => s.Id == id, ct);
        return (facility, slot);
    }

    public Task<Booking> CreateAsync(int authenticatedUserId, int facilitySlotId, CancellationToken ct = default) =>
        TransactionAsync(async () =>
        {
            await RequireMemberAsync(authenticatedUserId, ct);
            var (facility, slot) = await LoadSlotAsync(facilitySlotId, ct);
            policy.ValidateSlot(slot, facility);
            var allocation = await db.SlotAllocationRecords.SingleOrDefaultAsync(a => a.FacilitySlotId == facilitySlotId, ct);
            if (allocation is not null)
            {
                var held = await db.BookingRecords.SingleAsync(b => b.Id == allocation.BookingId, ct);
                if (held.Status == BookingStatus.PendingPayment && held.HoldExpiresAtUtc <= policy.Now)
                {
                    held.Status = BookingStatus.Expired;
                    db.SlotAllocationRecords.Remove(allocation);
                    await db.SaveChangesAsync(ct); // Release key before inserting a new allocation in SAME transaction.
                }
                else throw new BookingException("Someone has already reserved this time slot. Choose another time.");
            }
            var booking = new Booking
            {
                UserId = authenticatedUserId, FacilitySlotId = facilitySlotId,
                TotalAmount = facility.HourlyRate, Status = BookingStatus.PendingPayment,
                CreatedAtUtc = policy.Now, HoldExpiresAtUtc = policy.Now.AddMinutes(policy.Rules.HoldMinutes)
            };
            db.BookingRecords.Add(booking);
            await db.SaveChangesAsync(ct); // Get generated Booking.Id without committing.
            db.SlotAllocationRecords.Add(new SlotAllocation { FacilitySlotId = facilitySlotId, BookingId = booking.Id });
            return booking;
        }, ct);

    public async Task CancelAsync(int authenticatedUserId, int bookingId, CancellationToken ct = default)
    {
        await TransactionAsync(async () =>
        {
            var user = await RequireMemberAsync(authenticatedUserId, ct);
            var probe = await db.BookingRecords.AsNoTracking().SingleOrDefaultAsync(b => b.Id == bookingId && b.UserId == authenticatedUserId, ct);
            if (probe is null) throw new BookingException("Booking not found.");
            var (_, slot) = await LoadSlotAsync(probe.FacilitySlotId, ct);
            var booking = await db.BookingRecords.SingleAsync(b => b.Id == bookingId, ct);
            if (booking.Status == BookingStatus.Cancelled) return true; // Safe double submit.
            if (!policy.CanCancel(booking, slot)) throw new BookingException("This booking cannot be cancelled. Paid bookings need at least 24 hours' notice.");
            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAtUtc = policy.Now;
            booking.CancellationReason = "Cancelled by member";
            await ReleaseAsync(booking, ct);
            var payments = await db.PaymentRecords.Where(p => p.BookingId == bookingId && p.Status == PaymentStatus.Succeeded).ToListAsync(ct);
            foreach (var payment in payments) await QueueRefundAsync(payment, "Member cancellation", ct);
            await QueueMailAsync(booking, user.Email, NotificationKind.Cancellation, policy.Now, ct);
            return true;
        }, ct);
    }

    private async Task ReleaseAsync(Booking booking, CancellationToken ct)
    {
        var allocation = await db.SlotAllocationRecords.SingleOrDefaultAsync(a => a.BookingId == booking.Id, ct);
        if (allocation is not null) db.SlotAllocationRecords.Remove(allocation);
    }

    public async Task ExpireHoldsAsync(CancellationToken ct = default)
    {
        var ids = await db.BookingRecords.AsNoTracking()
            .Where(b => b.Status == BookingStatus.PendingPayment && b.HoldExpiresAtUtc <= policy.Now)
            .OrderBy(b => b.Id).Select(b => b.Id).Take(100).ToListAsync(ct);
        foreach (var id in ids)
        {
            await TransactionAsync(async () =>
            {
                var probe = await db.BookingRecords.AsNoTracking().SingleAsync(b => b.Id == id, ct);
                await LoadSlotAsync(probe.FacilitySlotId, ct);
                var b = await db.BookingRecords.SingleAsync(b => b.Id == id, ct);
                if (b.Status == BookingStatus.PendingPayment && b.HoldExpiresAtUtc <= policy.Now)
                { b.Status = BookingStatus.Expired; await ReleaseAsync(b, ct); }
                return true;
            }, ct);
        }
    }

    public async Task CompleteSessionsAsync(CancellationToken ct = default)
    {
        var ids = await db.BookingRecords.AsNoTracking().Where(b => b.Status == BookingStatus.Confirmed && b.FacilitySlot.EndUtc <= policy.Now)
            .OrderBy(b => b.Id).Select(b => b.Id).Take(100).ToListAsync(ct);
        foreach (var id in ids)
        {
            await TransactionAsync(async () =>
            {
                var probe = await db.BookingRecords.AsNoTracking().SingleAsync(b => b.Id == id, ct);
                var (_, slot) = await LoadSlotAsync(probe.FacilitySlotId, ct);
                var booking = await db.BookingRecords.SingleAsync(b => b.Id == id, ct);
                if (booking.Status == BookingStatus.Confirmed && slot.EndUtc <= policy.Now)
                {
                    booking.Status = await db.CheckInRecords.AnyAsync(c => c.BookingId == id, ct) ? BookingStatus.Completed : BookingStatus.NoShow;
                    await ReleaseAsync(booking, ct);
                }
                return true;
            }, ct);
        }
    }

    // D calls this ONLY AFTER validating the provider webhook signature and successful event type.
    // Not exposed as a public controller action and cannot be triggered by a success-page URL.
    public async Task ConfirmVerifiedPaymentAsync(string providerEventId, string providerReference,
        decimal verifiedAmount, string verifiedCurrency, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(providerEventId) || providerEventId.Length > 200)
            throw new BookingException("Invalid payment event reference.");
        await TransactionAsync(async () =>
        {
            var probe = await db.PaymentRecords.AsNoTracking().SingleOrDefaultAsync(p => p.ProviderReference == providerReference, ct);
            if (probe is null) throw new BookingException("Payment reference not found.");
            var bookingProbe = await db.BookingRecords.AsNoTracking().SingleAsync(b => b.Id == probe.BookingId, ct);
            await LoadSlotAsync(bookingProbe.FacilitySlotId, ct);
            var booking = await db.BookingRecords.Include(b => b.User).Include(b => b.FacilitySlot).SingleAsync(b => b.Id == probe.BookingId, ct);
            var payment = await db.PaymentRecords.SingleAsync(p => p.Id == probe.Id, ct);
            if (verifiedAmount != payment.Amount || payment.Amount != booking.TotalAmount || verifiedCurrency != "MYR" || payment.Currency != "MYR")
                throw new BookingException("Payment amount or currency does not match the booking.");
            var previous = await db.PaymentEventRecords.SingleOrDefaultAsync(e => e.Provider == payment.Provider && e.EventReference == providerEventId, ct);
            if (previous is not null)
            {
                if (previous.PaymentId != payment.Id) throw new BookingException("Payment event belongs to a different transaction.");
                return true;
            }
            db.PaymentEventRecords.Add(new PaymentEvent
            {
                PaymentId = payment.Id, Provider = payment.Provider, EventReference = providerEventId,
                EventType = "payment.succeeded", ReceivedAtUtc = policy.Now, ProcessedAtUtc = policy.Now
            });
            if (payment.Status is PaymentStatus.Succeeded or PaymentStatus.Refunded) return true;
            payment.Status = PaymentStatus.Succeeded;
            payment.PaidAtUtc ??= policy.Now; // D may prepopulate verified provider settlement time before calling.
            var allocation = await db.SlotAllocationRecords.SingleOrDefaultAsync(a => a.BookingId == booking.Id, ct);
            if (booking.Status == BookingStatus.PendingPayment && booking.HoldExpiresAtUtc > policy.Now
                && allocation?.FacilitySlotId == booking.FacilitySlotId)
            {
                booking.Status = BookingStatus.Confirmed;
                await QueueMailAsync(booking, booking.User.Email, NotificationKind.Confirmation, policy.Now, ct);
                var remindAt = booking.FacilitySlot.StartUtc.AddHours(-policy.Rules.ReminderHours);
                if (remindAt > policy.Now) await QueueMailAsync(booking, booking.User.Email, NotificationKind.Reminder, remindAt, ct);
            }
            else
            {
                if (booking.Status == BookingStatus.PendingPayment)
                { booking.Status = BookingStatus.Expired; await ReleaseAsync(booking, ct); }
                await QueueRefundAsync(payment, "Late or duplicate payment; booking not confirmed by this payment", ct);
            }
            return true;
        }, ct);
    }

    private async Task QueueRefundAsync(Payment payment, string reason, CancellationToken ct)
    {
        if (!await db.RefundRecords.AnyAsync(r => r.PaymentId == payment.Id, ct))
            db.RefundRecords.Add(new Refund { PaymentId = payment.Id, Amount = payment.Amount, Reason = reason, CreatedAtUtc = policy.Now });
    }

    private async Task QueueMailAsync(Booking booking, string email, NotificationKind kind, DateTimeOffset scheduled, CancellationToken ct)
    {
        if (!await db.BookingNotificationRecords.AnyAsync(n => n.BookingId == booking.Id && n.Kind == kind, ct))
            db.BookingNotificationRecords.Add(new BookingNotification
            { BookingId = booking.Id, RecipientEmail = email, Kind = kind, ScheduledAtUtc = scheduled });
    }
}
