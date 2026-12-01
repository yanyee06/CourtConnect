using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
[Index(nameof(CheckInTokenHash), IsUnique = true)]
public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public User User { get; set; } = null!;
    public int FacilitySlotId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public FacilitySlot FacilitySlot { get; set; } = null!;
    [Column(TypeName = "decimal(10,2)"), Range(typeof(decimal), "0.01", "99999.99")]
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.PendingPayment;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? HoldExpiresAtUtc { get; set; }
    public DateTimeOffset? CancelledAtUtc { get; set; }
    [StringLength(250)] public string? CancellationReason { get; set; }
    // SHA-256 of a random QR token, never the plaintext token.
    [StringLength(64)] public string? CheckInTokenHash { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
