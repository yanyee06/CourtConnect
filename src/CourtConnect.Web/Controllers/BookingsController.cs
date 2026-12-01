using CourtConnect.Web.Models;
using CourtConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourtConnect.Web.Data;
using CourtConnect.Web.ViewModels;
using System.Security.Claims;
namespace CourtConnect.Web.Controllers;
// Owner: Ong Ning. No user ID or price is trusted from the client.
[Authorize(Roles = Roles.Member)]
[ServiceFilter(typeof(BookingAccessFilter))]
public class BookingsController(ApplicationDbContext db, IBookingService service, BookingPolicy policy, IConfiguration config) : Controller
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index(BookingStatus? status, DateOnly? date, int page = 1, CancellationToken ct = default)
    {
        if (!ModelState.IsValid || status.HasValue && !Enum.IsDefined(status.Value)) return BadRequest("Invalid filter.");
        var query = db.BookingRecords.AsNoTracking().Include(b => b.FacilitySlot).ThenInclude(s => s.Facility)
            .Where(b => b.UserId == UserId);
        if (status.HasValue) query = query.Where(b => b.Status == status);
        if (date.HasValue)
        {
            var start = BookingPolicy.LocalStart(date.Value).ToUniversalTime();
            var end = start.AddDays(1);
            query = query.Where(b => b.FacilitySlot.StartUtc >= start && b.FacilitySlot.StartUtc < end);
        }
        var total = await query.CountAsync(ct);
        var pages = Math.Max(1, (int)Math.Ceiling(total / 10.0));
        page = Math.Clamp(page, 1, pages);
        return View(new BookingListViewModel
        {
            Items = await query.OrderByDescending(b => b.CreatedAtUtc).ThenByDescending(b => b.Id).Skip((page - 1) * 10).Take(10).ToListAsync(ct),
            Total = total, Page = page, Pages = pages, Status = status, Date = date
        });
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var booking = await db.BookingRecords.AsNoTracking().Include(b => b.FacilitySlot).ThenInclude(s => s.Facility)
            .SingleOrDefaultAsync(b => b.Id == id && b.UserId == UserId, ct);
        if (booking is null) return NotFound();
        return View(new BookingDetailsViewModel
        {
            Booking = booking, CanCancel = policy.CanCancel(booking, booking.FacilitySlot),
            Payments = await db.PaymentRecords.AsNoTracking().Where(p => p.BookingId == id).OrderByDescending(p => p.Id).ToListAsync(ct),
            Refunds = await db.RefundRecords.AsNoTracking().Where(r => r.Payment.BookingId == id).ToListAsync(ct),
            PaymentModuleReady = config.GetValue<bool>("Integration:PaymentModuleReady")
        });
    }

    public async Task<IActionResult> Create(int slotId, CancellationToken ct)
    {
        var slot = await db.FacilitySlotRecords.AsNoTracking().Include(s => s.Facility).SingleOrDefaultAsync(s => s.Id == slotId, ct);
        if (slot is null) return NotFound();
        try { policy.ValidateSlot(slot, slot.Facility); }
        catch (BookingException ex) { TempData["Error"] = ex.Message; return RedirectToAction("Index", "Calendar"); }
        ViewData["Slot"] = slot;
        return View(new CreateBookingViewModel { FacilitySlotId = slotId });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingViewModel model, CancellationToken ct)
    {
        if (!model.AcceptPolicy) ModelState.AddModelError(nameof(model.AcceptPolicy), "Please accept the booking policy.");
        if (ModelState.IsValid)
        {
            try
            {
                var booking = await service.CreateAsync(UserId, model.FacilitySlotId, ct);
                TempData["Success"] = "Your time slot is held for 10 minutes. Complete payment before it expires.";
                return RedirectToAction(nameof(Details), new { id = booking.Id });
            }
            catch (BookingException ex) { ModelState.AddModelError("", ex.Message); }
        }
        var slot = await db.FacilitySlotRecords.AsNoTracking().Include(s => s.Facility).SingleOrDefaultAsync(s => s.Id == model.FacilitySlotId, ct);
        if (slot is null) return NotFound();
        ViewData["Slot"] = slot;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        if (!await db.BookingRecords.AnyAsync(b => b.Id == id && b.UserId == UserId, ct)) return NotFound();
        try { await service.CancelAsync(UserId, id, ct); TempData["Success"] = "Booking cancelled. Any eligible payment is queued for a full refund."; }
        catch (BookingException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }
}
