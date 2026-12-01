using System.Data;
using System.Net;
using System.Net.Mail;
using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Services;

public class BookingMailService(ApplicationDbContext db, BookingPolicy policy,
    IConfiguration config, IWebHostEnvironment env, ILogger<BookingMailService> logger)
{
    public async Task SendDueAsync(CancellationToken ct)
    {
        var mode = config["BookingEmail:Mode"] ?? "Disabled";
        if (mode == "Disabled") return;
        if (mode == "Pickup" && !env.IsDevelopment()) return;
        var ids = await db.BookingNotificationRecords.AsNoTracking()
            .Where(n => (n.Status == NotificationStatus.Pending || n.Status == NotificationStatus.Failed)
                && n.ScheduledAtUtc <= policy.Now && n.Attempts < 5
                && (n.LeaseUntilUtc == null || n.LeaseUntilUtc <= policy.Now))
            .OrderBy(n => n.ScheduledAtUtc).Select(n => n.Id).Take(20).ToListAsync(ct);
        foreach (var id in ids)
        {
            BookingNotification? notice;
            try
            {
                await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
                notice = await db.BookingNotificationRecords.Include(n => n.Booking).ThenInclude(b => b.FacilitySlot).ThenInclude(s => s.Facility)
                    .SingleAsync(n => n.Id == id, ct);
                if (notice.Status is NotificationStatus.Sent or NotificationStatus.Skipped
                    || notice.LeaseUntilUtc > policy.Now || notice.Attempts >= 5 || notice.ScheduledAtUtc > policy.Now) continue;
                if (!StillRelevant(notice))
                {
                    notice.Status = NotificationStatus.Skipped;
                    await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); continue;
                }
                notice.Attempts++;
                notice.LeaseUntilUtc = policy.Now.AddMinutes(5);
                await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
            }
            catch (DbUpdateConcurrencyException) { db.ChangeTracker.Clear(); continue; }

            try
            {
                // Recheck after claiming: a cancelled booking must not receive a reminder.
                await db.Entry(notice.Booking).ReloadAsync(ct);
                if (!StillRelevant(notice)) notice.Status = NotificationStatus.Skipped;
                else
                {
                    using var message = BuildMessage(notice);
                    using var client = CreateClient(mode);
                    await client.SendMailAsync(message, ct).WaitAsync(TimeSpan.FromSeconds(30), ct);
                    notice.Status = NotificationStatus.Sent;
                    notice.SentAtUtc = policy.Now;
                }
                notice.LastError = null;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                notice.Status = NotificationStatus.Failed;
                notice.LastError = ex.GetType().Name + ": email delivery failed; check server email settings.";
                notice.ScheduledAtUtc = policy.Now.AddMinutes(Math.Min(30, Math.Pow(2, notice.Attempts)));
                logger.LogWarning("Booking email {Id} failed ({Type}); will retry up to five attempts.", id, ex.GetType().Name);
            }
            notice.LeaseUntilUtc = null;
            await db.SaveChangesAsync(ct);
        }
    }

    private bool StillRelevant(BookingNotification n) => n.Kind switch
    {
        NotificationKind.Confirmation => n.Booking.Status is BookingStatus.Confirmed or BookingStatus.Completed or BookingStatus.NoShow,
        NotificationKind.Cancellation => n.Booking.Status == BookingStatus.Cancelled,
        NotificationKind.Reminder => n.Booking.Status == BookingStatus.Confirmed && n.Booking.FacilitySlot.StartUtc > policy.Now,
        _ => false
    };

    private MailMessage BuildMessage(BookingNotification n)
    {
        var title = n.Kind switch { NotificationKind.Confirmation => "Booking confirmed", NotificationKind.Cancellation => "Booking cancelled", _ => "Your court booking is coming up" };
        var b = n.Booking;
        var note = n.Kind == NotificationKind.Cancellation
            ? "Your slot has been released. Any eligible payment is queued for a full refund; cancellation does not mean the refund has already arrived."
            : "Please arrive on time and have your booking reference ready.";
        var from = config["BookingEmail:From"] ?? "no-reply@courtconnect.test";
        return new MailMessage(from, n.RecipientEmail)
        {
            Subject = $"CourtConnect · {title} · CC-{b.Id}", IsBodyHtml = true,
            Body = $"<h1>{title}</h1><p>Booking <strong>CC-{b.Id}</strong></p><p>{WebUtility.HtmlEncode(b.FacilitySlot.Facility.Name)}</p>"
                + $"<p>{BookingPolicy.Display(b.FacilitySlot.StartUtc)} – {b.FacilitySlot.EndUtc.ToOffset(TimeSpan.FromHours(8)):HH:mm} (Malaysia)</p>"
                + $"<p>Total: RM {b.TotalAmount:0.00}</p><p>{note}</p><p>Thank you,<br>CourtConnect</p>"
        };
    }

    private SmtpClient CreateClient(string mode)
    {
        if (mode == "Pickup")
        {
            var folder = Path.Combine(env.ContentRootPath, "App_Data", "mail");
            Directory.CreateDirectory(folder);
            return new SmtpClient { DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory, PickupDirectoryLocation = folder };
        }
        if (mode != "Smtp") throw new InvalidOperationException("Set BookingEmail:Mode to Pickup, Smtp or Disabled.");
        var host = config["BookingEmail:Host"];
        if (string.IsNullOrWhiteSpace(host)) throw new InvalidOperationException("SMTP host not configured.");
        return new SmtpClient(host, config.GetValue<int>("BookingEmail:Port", 587))
        {
            EnableSsl = true, UseDefaultCredentials = false,
            Credentials = new NetworkCredential(config["BookingEmail:User"], config["BookingEmail:Password"])
        };
    }
}
