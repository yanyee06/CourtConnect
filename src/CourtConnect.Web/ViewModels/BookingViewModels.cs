using CourtConnect.Web.Models;
namespace CourtConnect.Web.ViewModels;

public class BookingListViewModel
{
    public List<Booking> Items { get; set; } = [];
    public BookingStatus? Status { get; set; }
    public DateOnly? Date { get; set; }
    public int? FacilityId { get; set; }
    public int? BookingId { get; set; }
    public int Page { get; set; } = 1;
    public int Pages { get; set; }
    public int Total { get; set; }
    public List<Facility> Facilities { get; set; } = [];
    public bool IsAdmin { get; set; }
}
public class BookingDetailsViewModel
{
    public Booking Booking { get; set; } = null!;
    public List<Payment> Payments { get; set; } = [];
    public List<Refund> Refunds { get; set; } = [];
    public List<BookingNotification> Notifications { get; set; } = [];
    public bool CanCancel { get; set; }
    public bool IsAdmin { get; set; }
    public bool PaymentModuleReady { get; set; }
}
public class BookingCalendarViewModel
{
    public IReadOnlyList<FacilityCard> Facilities { get; set; } = [];
    public int? FacilityId { get; set; }
    public DateOnly FirstDate { get; set; }
    public DateOnly LastDate { get; set; }
    public bool IsPreview { get; set; }
}
