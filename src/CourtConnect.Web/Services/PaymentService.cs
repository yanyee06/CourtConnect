using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace CourtConnect.Web.Services;

public class PaymentService
{
    private readonly ApplicationDbContext _db;

    public PaymentService(ApplicationDbContext db)
    {
        _db = db;
    }

    // 1. Process Payment Callback / Result
    public async Task<(bool Success, string Message)> ProcessPaymentAsync(
        int bookingId,
        string providerReference,
        bool isSuccess,
        string provider = "StripeTest")
    {
        var booking = await _db.BookingRecords
            .Include(b => b.FacilitySlot)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
            return (false, "Booking not found.");

        var now = DateTimeOffset.UtcNow;

        // Failed payment: allow retry within original 10-minute HoldExpiresAtUtc window
        if (!isSuccess)
        {
            var failedPayment = new Payment
            {
                BookingId = booking.Id,
                Amount = booking.TotalAmount,
                Provider = provider,
                ProviderReference = providerReference,
                Status = PaymentStatus.Failed,
                CreatedAtUtc = now,
                LastError = "Payment failed or cancelled at gateway."
            };
            _db.PaymentRecords.Add(failedPayment);
            await _db.SaveChangesAsync();

            _db.PaymentEventRecords.Add(new PaymentEvent
            {
                PaymentId = failedPayment.Id,
                Provider = provider,
                EventReference = $"EVT-{providerReference}",
                EventType = "payment.failed",
                ReceivedAtUtc = now,
                ProcessedAtUtc = DateTimeOffset.UtcNow
            });
            await _db.SaveChangesAsync();

            return (false, "Payment failed. Please retry before your 10-minute reservation expires.");
        }

        // RULE: Late payment protection -> if booking already expired, do NOT restore; record & trigger full refund
        if (booking.Status == BookingStatus.Expired || (booking.HoldExpiresAtUtc.HasValue && now > booking.HoldExpiresAtUtc.Value))
        {
            booking.Status = BookingStatus.Expired;

            var latePayment = new Payment
            {
                BookingId = booking.Id,
                Amount = booking.TotalAmount,
                Provider = provider,
                ProviderReference = providerReference,
                Status = PaymentStatus.Succeeded,
                CreatedAtUtc = now,
                PaidAtUtc = now
            };
            _db.PaymentRecords.Add(latePayment);
            await _db.SaveChangesAsync();

            _db.PaymentEventRecords.Add(new PaymentEvent
            {
                PaymentId = latePayment.Id,
                Provider = provider,
                EventReference = $"EVT-{providerReference}",
                EventType = "payment.succeeded.late",
                ReceivedAtUtc = now,
                ProcessedAtUtc = DateTimeOffset.UtcNow
            });
            await _db.SaveChangesAsync();

            await ProcessRefundAsync(latePayment.Id, "Automatic refund: payment received after 10-minute booking expiration.");
            return (false, "Your 10-minute reservation expired before payment completed. Your booking was not restored and a full refund has been initiated.");
        }

        // Normal successful payment within 10-minute window
        var payment = new Payment
        {
            BookingId = booking.Id,
            Amount = booking.TotalAmount,
            Provider = provider,
            ProviderReference = providerReference,
            Status = PaymentStatus.Succeeded,
            CreatedAtUtc = now,
            PaidAtUtc = now
        };

        booking.Status = BookingStatus.Confirmed;
        _db.PaymentRecords.Add(payment);
        await _db.SaveChangesAsync();

        _db.PaymentEventRecords.Add(new PaymentEvent
        {
            PaymentId = payment.Id,
            Provider = provider,
            EventReference = $"EVT-{providerReference}",
            EventType = "payment.succeeded",
            ReceivedAtUtc = now,
            ProcessedAtUtc = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();

        return (true, "Payment successful! Your booking is now confirmed.");
    }

    // 2. Cancel Booking & Full Refund (>= 24 hours before session start)
    public async Task<(bool Success, string Message)> CancelAndRefundAsync(int bookingId, int userId)
    {
        var booking = await _db.BookingRecords
            .Include(b => b.FacilitySlot)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

        if (booking == null)
            return (false, "Booking not found.");

        var now = DateTimeOffset.UtcNow;

        // Unpaid booking: cancel anytime and release slot immediately
        if (booking.Status == BookingStatus.PendingPayment)
        {
            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAtUtc = now;
            booking.CancellationReason = "Cancelled by member before payment.";
            await _db.SaveChangesAsync();
            return (true, "Unpaid booking cancelled and slot released.");
        }

        if (booking.Status != BookingStatus.Confirmed)
            return (false, "Only confirmed bookings can be cancelled for a refund.");

        // RULE: Paid booking must be cancelled at least 24 hours prior to start
        if ((booking.FacilitySlot.StartUtc - now).TotalHours < 24)
            return (false, "Confirmed bookings can only be cancelled at least 24 hours before the session starts.");

        var payment = await _db.PaymentRecords
            .FirstOrDefaultAsync(p => p.BookingId == booking.Id && p.Status == PaymentStatus.Succeeded);

        if (payment == null)
            return (false, "No completed payment record found for this booking.");

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAtUtc = now;
        booking.CancellationReason = "Member cancelled >= 24 hours prior to start.";
        await _db.SaveChangesAsync();

        return await ProcessRefundAsync(payment.Id, "Member cancelled booking >= 24 hours before start time.");
    }

    // 3. Process Full Refund
    public async Task<(bool Success, string Message)> ProcessRefundAsync(int paymentId, string reason)
    {
        var payment = await _db.PaymentRecords.FindAsync(paymentId);
        if (payment == null)
            return (false, "Payment record not found.");

        var existingRefund = await _db.RefundRecords.FirstOrDefaultAsync(r => r.PaymentId == paymentId);
        if (existingRefund != null && existingRefund.Status == RefundStatus.Succeeded)
            return (true, "Refund was already processed.");

        var now = DateTimeOffset.UtcNow;
        var refund = existingRefund ?? new Refund
        {
            PaymentId = payment.Id,
            Amount = payment.Amount,
            Reason = reason,
            Status = RefundStatus.Pending,
            CreatedAtUtc = now
        };

        if (existingRefund == null)
            _db.RefundRecords.Add(refund);

        await _db.SaveChangesAsync();

        try
        {
            refund.Status = RefundStatus.Succeeded;
            refund.CompletedAtUtc = DateTimeOffset.UtcNow;
            refund.ProviderReference = $"REF-{Guid.NewGuid():N}"[..16].ToUpper();
            payment.Status = PaymentStatus.Refunded;
            await _db.SaveChangesAsync();

            return (true, "Booking cancelled and full refund processed.");
        }
        catch (Exception ex)
        {
            refund.Status = RefundStatus.Failed;
            refund.LastError = ex.Message;
            await _db.SaveChangesAsync();
            return (false, "Booking cancelled, but refund failed. Status marked as Refund Failed.");
        }
    }

    public static string ComputeSha256(string raw)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
