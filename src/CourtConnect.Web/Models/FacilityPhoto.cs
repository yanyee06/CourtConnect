using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
public class FacilityPhoto
{
    public int Id { get; set; }
    public int FacilityId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public Facility Facility { get; set; } = null!;
    [Required, StringLength(255)] public string Path { get; set; } = "";
    [StringLength(150)] public string AltText { get; set; } = "";
    public int SortOrder { get; set; }
}
