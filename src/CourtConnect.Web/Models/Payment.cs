using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CourtConnect.Web.Models;

[Index(nameof(ProviderReference), IsUnique = true)]
public class Payment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public Booking Booking { get; set; } = null!;
    [Column(TypeName = "decimal(10,2)"), Range(typeof(decimal), "0.01", "99999.99")]
    public decimal Amount { get; set; }
    [Required, StringLength(3)] public string Currency { get; set; } = "MYR";
    [StringLength(50)] public string Provider { get; set; } = "StripeTest";
    [StringLength(200)] public string? ProviderReference { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PaidAtUtc { get; set; }
    [StringLength(500)] public string? LastError { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
