using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using CourtConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CourtConnect.Web.Controllers;

[Authorize]
public class PaymentsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly PaymentService _paymentService;

    public PaymentsController(ApplicationDbContext db, PaymentService paymentService)
    {
        _db = db;
        _paymentService = paymentService;
    }

    // GET: /Payments/Checkout?bookingId=1
    public async Task<IActionResult> Checkout(int bookingId)
    {
        var booking = await _db.BookingRecords
            .Include(b => b.FacilitySlot)
                .ThenInclude(s => s.Facility)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null) return NotFound();

        if (booking.Status != BookingStatus.PendingPayment ||
            (booking.HoldExpiresAtUtc.HasValue && DateTimeOffset.UtcNow > booking.HoldExpiresAtUtc.Value))
        {
            TempData["Error"] = "This booking has expired or is no longer awaiting payment.";
            return RedirectToAction("Details", "Bookings", new { id = bookingId });
        }

        return View(booking);
    }

    // POST: /Payments/ProcessGateway
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessGateway(int bookingId, string outcome, string paymentMethod = "StripeTest")
    {
        bool isSuccess = outcome == "success";
        string providerRef = $"TXN_{DateTimeOffset.UtcNow:yyyyMMddHHmmss}_{Random.Shared.Next(1000, 9999)}";

        var result = await _paymentService.ProcessPaymentAsync(bookingId, providerRef, isSuccess, paymentMethod);

        if (result.Success)
        {
            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Success), new { bookingId });
        }

        TempData["Error"] = result.Message;
        return RedirectToAction(nameof(PaymentCancel), new { bookingId });
    }

    // GET: /Payments/Success?bookingId=1
    public async Task<IActionResult> Success(int bookingId)
    {
        var payment = await _db.PaymentRecords
            .Include(p => p.Booking)
                .ThenInclude(b => b.FacilitySlot)
                    .ThenInclude(s => s.Facility)
            .FirstOrDefaultAsync(p => p.BookingId == bookingId && p.Status == PaymentStatus.Succeeded);

        if (payment == null)
            return RedirectToAction("Details", "Bookings", new { id = bookingId });

        return View(payment);
    }

    // GET: /Payments/PaymentCancel?bookingId=1
    public async Task<IActionResult> PaymentCancel(int bookingId)
    {
        var booking = await _db.BookingRecords
            .Include(b => b.FacilitySlot)
                .ThenInclude(s => s.Facility)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null) return NotFound();

        return View(booking);
    }

    // POST: /Payments/CancelBooking
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking(int bookingId)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _paymentService.CancelAndRefundAsync(bookingId, userId);

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction("Details", "Bookings", new { id = bookingId });
    }

    // GET: /Payments/Receipt?bookingId=1
    public async Task<IActionResult> Receipt(int bookingId)
    {
        var payment = await _db.PaymentRecords
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.FacilitySlot)
                    .ThenInclude(s => s.Facility)
            .FirstOrDefaultAsync(p => p.BookingId == bookingId &&
                (p.Status == PaymentStatus.Succeeded || p.Status == PaymentStatus.Refunded));

        if (payment == null)
            return NotFound("Receipt is only available for paid bookings.");

        return View(payment);
    }
}
