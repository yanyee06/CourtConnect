using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;
[Index(nameof(Email), IsUnique = true)]
public class User
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
    [Required, StringLength(512)] public string PasswordHash { get; set; } = "";
    [Required, RegularExpression("^(Admin|Member)$"), StringLength(20)]
    public string Role { get; set; } = Roles.Member;
    public bool IsActive { get; set; } = true;
    public bool EmailVerified { get; set; }
    // Increment on password changes / account deactivation; validate against cookie claim.
    public int SecurityVersion { get; set; }
    public int FailedLoginCount { get; set; }
    public DateTimeOffset? LockoutUntilUtc { get; set; }
    [StringLength(255)] public string? PhotoPath { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
