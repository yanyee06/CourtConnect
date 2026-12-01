using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Models;

// Owner A: single-use verification/reset links. Token generation/redemption is not implemented.
[Index(nameof(TokenHash), IsUnique = true)]
public class AccountToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    [DeleteBehavior(DeleteBehavior.NoAction)] public User User { get; set; } = null!;
    [Required, StringLength(64)] public string TokenHash { get; set; } = "";
    public AccountTokenPurpose Purpose { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? UsedAtUtc { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
