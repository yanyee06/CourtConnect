using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;

// Owner C: queue/log for confirmation, cancellation and scheduled reminder email.
[Index(nameof(BookingId), nameof(Kind), IsUnique = true)]
public class BookingNotification
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public Booking Booking { get; set; } = null!;
    public NotificationKind Kind { get; set; }
    [Required, EmailAddress, StringLength(254)] public string RecipientEmail { get; set; } = "";
    public DateTimeOffset ScheduledAtUtc { get; set; }
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public DateTimeOffset? SentAtUtc { get; set; }
    public int Attempts { get; set; }
    public DateTimeOffset? LeaseUntilUtc { get; set; }
    [StringLength(500)] public string? LastError { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
