using System.ComponentModel.DataAnnotations;
namespace CourtConnect.Web.ViewModels;
// Do not bind user ID, price or status from the browser. Resolve them on the server.
public class CreateBookingViewModel
{
    [Range(1, int.MaxValue)] public int FacilitySlotId { get; set; }
    [Range(typeof(bool), "true", "true", ErrorMessage = "Please accept the booking policy.")]
    public bool AcceptPolicy { get; set; }
}
