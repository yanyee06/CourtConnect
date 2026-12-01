using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
// Only ACTIVE holds/confirmed reservations live here; booking history stays in Booking.
// PK guarantees one allocation per slot. Create booking + allocation in ONE transaction.
[Index(nameof(BookingId), IsUnique = true)]
public class SlotAllocation
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)] public int FacilitySlotId { get; set; }
    [ForeignKey(nameof(FacilitySlotId)), DeleteBehavior(DeleteBehavior.NoAction)] public FacilitySlot FacilitySlot { get; set; } = null!;
    public int BookingId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public Booking Booking { get; set; } = null!;
}
