using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
[Index(nameof(BookingId), IsUnique = true)]
public class CheckIn
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public Booking Booking { get; set; } = null!;
    public int CheckedInByUserId { get; set; }
    [ForeignKey(nameof(CheckedInByUserId)), DeleteBehavior(DeleteBehavior.NoAction)]
    public User CheckedInByUser { get; set; } = null!;
    public DateTimeOffset CheckedInAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
