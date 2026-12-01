using CourtConnect.Web.ViewModels;
namespace CourtConnect.Web.Services;
public static class ModuleRegistry
{
    public static readonly ModuleViewModel[] All =
    [
        new("A", "Swee Jia", "Accounts & security", ["Cookie login / logout", "Registration & profile", "Admin account management"], ["Email verification", "Password recovery", "Login lockout", "Avatar crop"]),
        new("B", "Wei Ming", "Facilities & availability", ["Facility management", "Facility catalogue", "Opening hours & blocked slots"], ["Multiple photos", "Drag-and-drop upload", "AJAX search / filter / paging"]),
        new("C", "Ong Ning", "Bookings & cancellations", ["Create booking", "My bookings & cancellation", "Admin booking management"], ["Interactive slot calendar", "Confirmation / cancellation emails", "Scheduled reminders"]),
        new("D", "Yan Yee", "Payments & operations", ["Payment / refund records", "Check-in management", "Usage / revenue reporting"], ["Test payment provider", "PDF receipt", "QR check-in", "Interactive charts"])
    ];
}
