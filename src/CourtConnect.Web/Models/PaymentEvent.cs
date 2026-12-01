using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;

// Owner D: record verified callback IDs in the same transaction as payment state changes.
[Index(nameof(Provider), nameof(EventReference), IsUnique = true)]
public class PaymentEvent
{
    public int Id { get; set; }
    public int PaymentId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public Payment Payment { get; set; } = null!;
    [Required, StringLength(30)] public string Provider { get; set; } = "StripeTest";
    [Required, StringLength(200)] public string EventReference { get; set; } = "";
    [Required, StringLength(100)] public string EventType { get; set; } = "";
    public DateTimeOffset ReceivedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ProcessedAtUtc { get; set; }
}
