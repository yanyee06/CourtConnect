using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using CourtConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CourtConnect.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /Admin/CheckIn
    public async Task<IActionResult> CheckIn(string? search)
    {
        var query = _db.BookingRecords
            .Include(b => b.User)
            .Include(b => b.FacilitySlot)
                .ThenInclude(s => s.Facility)
            .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(b =>
                b.Id.ToString() == search ||
                b.User.Email.Contains(search) ||
                b.User.Name.Contains(search));
        }

        return View(await query.OrderBy(b => b.FacilitySlot.StartUtc).Take(50).ToListAsync());
    }

    // POST: /Admin/DoCheckIn (Supports Booking ID or QR Token string)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoCheckIn(string codeOrId, string method = "Manual")
    {
        Booking? booking = null;

        if (int.TryParse(codeOrId?.Trim(), out int bookingId))
        {
            booking = await _db.BookingRecords
                .Include(b => b.FacilitySlot)
                .FirstOrDefaultAsync(b => b.Id == bookingId);
        }
        else if (!string.IsNullOrWhiteSpace(codeOrId))
        {
            string hash = PaymentService.ComputeSha256(codeOrId.Trim());
            booking = await _db.BookingRecords
                .Include(b => b.FacilitySlot)
                .FirstOrDefaultAsync(b => b.CheckInTokenHash == hash || b.CheckInTokenHash == codeOrId.Trim());
        }

        if (booking == null || booking.Status != BookingStatus.Confirmed)
        {
            TempData["Error"] = "Invalid, cancelled, or unpaid booking.";
            return RedirectToAction(nameof(CheckIn));
        }

        if (await _db.CheckInRecords.AnyAsync(c => c.BookingId == booking.Id))
        {
            TempData["Error"] = "This booking has already been checked in.";
            return RedirectToAction(nameof(CheckIn));
        }

        var now = DateTimeOffset.UtcNow;
        if (now < booking.FacilitySlot.StartUtc.AddMinutes(-15) || now > booking.FacilitySlot.EndUtc)
        {
            TempData["Error"] = "Check-in is only allowed from 15 minutes before session start until session ends.";
            return RedirectToAction(nameof(CheckIn));
        }

        int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        _db.CheckInRecords.Add(new CheckIn
        {
            BookingId = booking.Id,
            CheckedInByUserId = adminId,
            CheckedInAtUtc = now
        });

        booking.Status = BookingStatus.Completed;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Booking #{booking.Id} checked in successfully via {method}.";
        return RedirectToAction(nameof(CheckIn));
    }

    // GET: /Admin/Reports
    public async Task<IActionResult> Reports(DateTime? from, DateTime? to)
    {
        var startDate = (from ?? DateTime.UtcNow.AddDays(-30)).Date;
        var endDate = (to ?? DateTime.UtcNow).Date.AddDays(1).AddTicks(-1);
        var startOffset = new DateTimeOffset(startDate, TimeSpan.Zero);
        var endOffset = new DateTimeOffset(endDate, TimeSpan.Zero);

        var totalPaid = await _db.PaymentRecords
            .Where(p => (p.Status == PaymentStatus.Succeeded || p.Status == PaymentStatus.Refunded)
                     && p.PaidAtUtc >= startOffset && p.PaidAtUtc <= endOffset)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var totalRefunded = await _db.RefundRecords
            .Where(r => r.Status == RefundStatus.Succeeded
                     && r.CompletedAtUtc >= startOffset && r.CompletedAtUtc <= endOffset)
            .SumAsync(r => (decimal?)r.Amount) ?? 0m;

        var usage = await _db.BookingRecords
            .Include(b => b.FacilitySlot)
                .ThenInclude(s => s.Facility)
            .Where(b => b.FacilitySlot.StartUtc >= startOffset && b.FacilitySlot.StartUtc <= endOffset
                     && (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed || b.Status == BookingStatus.NoShow))
            .GroupBy(b => b.FacilitySlot.Facility.Name)
            .Select(g => new
            {
                Facility = g.Key,
                Completed = g.Count(x => x.Status == BookingStatus.Completed),
                NoShow = g.Count(x => x.Status == BookingStatus.NoShow)
            })
            .ToListAsync();

        ViewBag.From = startDate.ToString("yyyy-MM-dd");
        ViewBag.To = endDate.ToString("yyyy-MM-dd");
        ViewBag.TotalPaid = totalPaid;
        ViewBag.TotalRefunded = totalRefunded;
        ViewBag.NetRevenue = totalPaid - totalRefunded;
        ViewBag.UsageJson = System.Text.Json.JsonSerializer.Serialize(usage);

        return View();
    }
}
