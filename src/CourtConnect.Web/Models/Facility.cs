using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
[Index(nameof(Name), IsUnique = true)]
public class Facility
{
    public int Id { get; set; }
    public int SportTypeId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public SportType SportType { get; set; } = null!;
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(1500)] public string Description { get; set; } = "";
    [Range(typeof(decimal), "0.01", "99999.99"), Column(TypeName = "decimal(10,2)")]
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;
    [Timestamp] public byte[] RowVersion { get; set; } = [];
    public List<FacilityPhoto> Photos { get; set; } = [];
}
