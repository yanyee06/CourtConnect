using CourtConnect.Web.Data;
using CourtConnect.Web.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Services;
public class FacilityCatalogue(ApplicationDbContext db, IWebHostEnvironment env, IConfiguration config)
{
    public bool IsSample => env.IsDevelopment() && config.GetValue<bool>("Preview:UseSampleCatalogue");
    public async Task<IReadOnlyList<FacilityCard>> GetAsync(CancellationToken ct = default)
    {
        if (IsSample) return Samples;
        return await db.FacilityRecords.AsNoTracking().Where(f => f.IsActive)
            .OrderBy(f => f.Name)
            .Select(f => new FacilityCard(f.Id, f.Name, f.SportType.Name, f.HourlyRate, f.Description))
            .ToListAsync(ct);
    }
    private static readonly FacilityCard[] Samples =
    [
        new(1, "Badminton Court 01", "Badminton", 25m, "Indoor court · Standard hourly session"),
        new(2, "Badminton Court 02", "Badminton", 25m, "Indoor court · Space for doubles"),
        new(3, "Basketball Court 01", "Basketball", 60m, "Full court · Bring your team"),
        new(4, "Tennis Court 01", "Tennis", 40m, "Outdoor court · Singles or doubles")
    ];
}
