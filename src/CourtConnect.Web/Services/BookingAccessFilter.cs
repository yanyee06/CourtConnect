using System.Security.Claims;
using CourtConnect.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Services;

// Validate account state as well as cookie roles on C's protected pages.
public class BookingAccessFilter(ApplicationDbContext db) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var principal = context.HttpContext.User;
        if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
        { context.Result = new ChallengeResult(); return; }
        var user = await db.UserRecords.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, context.HttpContext.RequestAborted);
        if (user is null || !user.IsActive || !user.EmailVerified
            || user.Role != principal.FindFirstValue(ClaimTypes.Role)
            || principal.FindFirstValue("SecurityVersion") != user.SecurityVersion.ToString())
        { context.Result = new ForbidResult(); return; }
        await next();
    }
}
