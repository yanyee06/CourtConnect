using CourtConnect.Web.Data;
using CourtConnect.Web.Services;
using CourtConnect.Web.ViewModels;
using CourtConnect.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Controllers;

public class CalendarController(ApplicationDbContext db, FacilityCatalogue catalogue, BookingPolicy policy) : Controller
{
    public async Task<IActionResult> Index(int? facilityId, CancellationToken ct) => View(new BookingCalendarViewModel
    {
        Facilities = await catalogue.GetAsync(ct), FacilityId = facilityId,
        FirstDate = policy.Today, LastDate = policy.LastDate, IsPreview = catalogue.IsSample
    });

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Slots(int facilityId, DateOnly date, CancellationToken ct)
    {
        if (!ModelState.IsValid || date < policy.Today || date > policy.LastDate) return BadRequest(new { error = "Choose a date in the booking window." });
        if (catalogue.IsSample)
        {
            var facility = (await catalogue.GetAsync(ct)).FirstOrDefault(f => f.Id == facilityId);
            if (facility is null) return NotFound();
            return Json(new { preview = true, slots = Enumerable.Range(8, 14).Select(h => new { id = 0, start = $"{h:00}:00", end = $"{h+1:00}:00", price = facility.HourlyRate, available = false, reason = "Preview" }) });
        }
        var court = await db.FacilityRecords.AsNoTracking().SingleOrDefaultAsync(f => f.Id == facilityId && f.IsActive, ct);
        if (court is null) return NotFound();
        var start = BookingPolicy.LocalStart(date).ToUniversalTime();
        var end = start.AddDays(1);
        var slots = await db.FacilitySlotRecords.AsNoTracking().Where(s => s.FacilityId == facilityId && s.StartUtc >= start && s.StartUtc < end).OrderBy(s => s.StartUtc).ToListAsync(ct);
        var occupied = await db.SlotAllocationRecords.AsNoTracking()
            .Where(a => a.FacilitySlot.FacilityId == facilityId && a.FacilitySlot.StartUtc >= start && a.FacilitySlot.StartUtc < end)
            .Select(a => new { a.FacilitySlotId, a.Booking.Status, a.Booking.HoldExpiresAtUtc }).ToListAsync(ct);
        return Json(new { preview = false, slots = slots.Select(s =>
        {
            string? reason = null;
            try { policy.ValidateSlot(s, court); } catch (BookingException ex) { reason = ex.Message; }
            var hold = occupied.FirstOrDefault(a => a.FacilitySlotId == s.Id);
            if (hold is not null && !(hold.Status == BookingStatus.PendingPayment && hold.HoldExpiresAtUtc <= policy.Now)) reason = "Reserved";
            return new { id = s.Id, start = s.StartUtc.ToOffset(TimeSpan.FromHours(8)).ToString("HH:mm"), end = s.EndUtc.ToOffset(TimeSpan.FromHours(8)).ToString("HH:mm"), price = court.HourlyRate, available = reason is null, reason };
        }) });
    }
}
