using CourtConnect.Web.Models;
using Microsoft.Extensions.Options;
namespace CourtConnect.Web.Services;

public sealed class BookingException(string message) : Exception(message);

public class BookingPolicy(IOptions<BookingRules> options, TimeProvider clock)
{
    public BookingRules Rules => options.Value;
    public DateTimeOffset Now => clock.GetUtcNow();
    public DateOnly Today => DateOnly.FromDateTime(Now.ToOffset(TimeSpan.FromHours(8)).DateTime);
    public DateOnly LastDate => Today.AddDays(Rules.AdvanceDays - 1);
    public static DateTimeOffset LocalStart(DateOnly date) => new(date.ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(8));
    public static string Display(DateTimeOffset value) => value.ToOffset(TimeSpan.FromHours(8)).ToString("dd MMM yyyy, HH:mm");

    public void ValidateSlot(FacilitySlot slot, Facility facility)
    {
        var local = slot.StartUtc.ToOffset(TimeSpan.FromHours(8));
        var date = DateOnly.FromDateTime(local.DateTime);
        if (!facility.IsActive || slot.IsBlocked) throw new BookingException("This court is not available.");
        if (date < Today || date > LastDate) throw new BookingException("Choose a date within the next 14 calendar days.");
        if (slot.StartUtc < Now.AddMinutes(Rules.MinimumLeadMinutes)) throw new BookingException("Book at least one hour before the session starts.");
        if (local.Minute != 0 || local.Second != 0 || local.Ticks % TimeSpan.TicksPerSecond != 0
            || local.Hour < Rules.OpenHour || local.Hour >= Rules.CloseHour
            || slot.EndUtc != slot.StartUtc.AddMinutes(Rules.SlotMinutes))
            throw new BookingException("This time slot does not match the centre's opening hours.");
        if (facility.HourlyRate <= 0 || facility.HourlyRate > 99999.99m)
            throw new BookingException("This court's price needs to be updated by the administrator.");
    }

    public bool CanCancel(Booking booking, FacilitySlot slot) =>
        booking.Status == BookingStatus.PendingPayment && booking.HoldExpiresAtUtc > Now
        || booking.Status == BookingStatus.Confirmed && slot.StartUtc >= Now.AddHours(Rules.CancellationHours);
}
