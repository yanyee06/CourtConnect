using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
[Index(nameof(FacilityId), nameof(StartUtc), IsUnique = true)]
public class FacilitySlot
{
    public int Id { get; set; }
    public int FacilityId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public Facility Facility { get; set; } = null!;
    public DateTimeOffset StartUtc { get; set; }
    public DateTimeOffset EndUtc { get; set; }
    public bool IsBlocked { get; set; }
    [StringLength(250)] public string? BlockReason { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
