namespace CourtConnect.Web.Models;
// Leader-approved v1.0 baseline, 2026-11-12. Services must enforce these values.
public sealed class BookingRules
{
    public int AdvanceDays { get; set; } = 14;
    public int SlotMinutes { get; set; } = 60;
    public int HoldMinutes { get; set; } = 10;
    public int CancellationHours { get; set; } = 24;
    public int OpenHour { get; set; } = 8;
    public int CloseHour { get; set; } = 22;
    public int MinimumLeadMinutes { get; set; } = 60;
    public int CheckInEarlyMinutes { get; set; } = 15;
    public int ReminderHours { get; set; } = 24;
    public string TimeZoneId { get; set; } = "Asia/Kuala_Lumpur";
}
