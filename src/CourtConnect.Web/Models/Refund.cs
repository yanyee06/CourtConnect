using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
[Index(nameof(PaymentId), IsUnique = true)]
[Index(nameof(ProviderReference), IsUnique = true)]
[Index(nameof(RequestKey), IsUnique = true)]
public class Refund
{
    public int Id { get; set; }
    public int PaymentId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public Payment Payment { get; set; } = null!;
    public Guid RequestKey { get; set; } = Guid.NewGuid();
    [Column(TypeName = "decimal(10,2)"), Range(typeof(decimal), "0.01", "99999.99")]
    public decimal Amount { get; set; }
    [StringLength(200)] public string? ProviderReference { get; set; }
    public RefundStatus Status { get; set; } = RefundStatus.Pending;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAtUtc { get; set; }
    [StringLength(250)] public string? Reason { get; set; }
    [StringLength(500)] public string? LastError { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
