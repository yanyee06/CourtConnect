using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
[Index(nameof(Name), IsUnique = true)]
public class SportType
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
}
