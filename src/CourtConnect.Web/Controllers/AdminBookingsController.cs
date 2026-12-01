using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using CourtConnect.Web.Services;
using CourtConnect.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
[ServiceFilter(typeof(BookingAccessFilter))]
public class AdminBookingsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(BookingStatus? status, DateOnly? date, int? facilityId, int? bookingId, int page = 1, CancellationToken ct = default)
    {
        if (!ModelState.IsValid || status.HasValue && !Enum.IsDefined(status.Value)) return BadRequest("Invalid filter.");
        var query = db.BookingRecords.AsNoTracking().Include(b => b.User).Include(b => b.FacilitySlot).ThenInclude(s => s.Facility).AsQueryable();
        if (status.HasValue) query = query.Where(b => b.Status == status);
        if (facilityId.HasValue) query = query.Where(b => b.FacilitySlot.FacilityId == facilityId);
        if (bookingId.HasValue) query = query.Where(b => b.Id == bookingId);
        if (date.HasValue)
        {
            var start = BookingPolicy.LocalStart(date.Value).ToUniversalTime(); var end = start.AddDays(1);
            query = query.Where(b => b.FacilitySlot.StartUtc >= start && b.FacilitySlot.StartUtc < end);
        }
        var total = await query.CountAsync(ct); var pages = Math.Max(1, (int)Math.Ceiling(total / 10.0)); page = Math.Clamp(page, 1, pages);
        return View("~/Views/Bookings/Index.cshtml", new BookingListViewModel
        {
            Items = await query.OrderByDescending(b => b.CreatedAtUtc).ThenByDescending(b => b.Id).Skip((page - 1) * 10).Take(10).ToListAsync(ct),
            Total = total, Page = page, Pages = pages, Status = status, Date = date, FacilityId = facilityId, BookingId = bookingId,
            Facilities = await db.FacilityRecords.AsNoTracking().OrderBy(f => f.Name).ToListAsync(ct), IsAdmin = true
        });
    }
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var booking = await db.BookingRecords.AsNoTracking().Include(b => b.User).Include(b => b.FacilitySlot).ThenInclude(s => s.Facility).SingleOrDefaultAsync(b => b.Id == id, ct);
        if (booking is null) return NotFound();
        return View("~/Views/Bookings/Details.cshtml", new BookingDetailsViewModel
        {
            Booking = booking, IsAdmin = true,
            Payments = await db.PaymentRecords.AsNoTracking().Where(p => p.BookingId == id).OrderByDescending(p => p.Id).ToListAsync(ct),
            Refunds = await db.RefundRecords.AsNoTracking().Where(r => r.Payment.BookingId == id).ToListAsync(ct),
            Notifications = await db.BookingNotificationRecords.AsNoTracking().Where(n => n.BookingId == id).OrderBy(n => n.Id).ToListAsync(ct)
        });
    }
}
