using CourtConnect.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Data;

// Optional developer sample data. Run Update-Database first. No users/passwords are created.
public static class DevelopmentData
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if ((await db.Database.GetPendingMigrationsAsync()).Any())
            throw new InvalidOperationException("Run Update-Database before seeding.");
        using var transaction = await db.Database.BeginTransactionAsync();
        foreach (var name in new[] { "Badminton", "Basketball", "Tennis" })
        {
            if (!await db.SportTypeRecords.AnyAsync(t => t.Name == name))
                db.SportTypeRecords.Add(new SportType { Name = name });
        }
        await db.SaveChangesAsync();
        var samples = new[]
        {
            (Name: "Badminton Court 01", Sport: "Badminton", Price: 25m),
            (Name: "Badminton Court 02", Sport: "Badminton", Price: 25m),
            (Name: "Basketball Court 01", Sport: "Basketball", Price: 60m),
            (Name: "Tennis Court 01", Sport: "Tennis", Price: 40m)
        };
        foreach (var sample in samples)
        {
            if (!await db.FacilityRecords.AnyAsync(f => f.Name == sample.Name))
            {
                var type = await db.SportTypeRecords.SingleAsync(t => t.Name == sample.Sport);
                db.FacilityRecords.Add(new Facility
                {
                    Name = sample.Name, SportTypeId = type.Id, HourlyRate = sample.Price,
                    Description = "Development sample facility. Update details before demonstration."
                });
            }
        }
        await db.SaveChangesAsync();
        // Malaysia stays UTC+08:00. Business calendar includes today + next 13 local dates.
        var today = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8)).Date;
        var facilities = await db.FacilityRecords.Where(f => f.IsActive).ToListAsync();
        foreach (var facility in facilities)
        {
            for (var day = 0; day < 14; day++)
            {
                for (var hour = 8; hour < 22; hour++)
                {
                    var local = DateTime.SpecifyKind(today.AddDays(day).AddHours(hour), DateTimeKind.Unspecified);
                    var start = new DateTimeOffset(local, TimeSpan.FromHours(8)).ToUniversalTime();
                    if (start <= DateTimeOffset.UtcNow) continue;
                    if (await db.FacilitySlotRecords.AnyAsync(s => s.FacilityId == facility.Id && s.StartUtc == start)) continue;
                    db.FacilitySlotRecords.Add(new FacilitySlot
                    {
                        FacilityId = facility.Id, StartUtc = start, EndUtc = start.AddHours(1)
                    });
                }
            }
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        Console.WriteLine("Development facilities and future slots are ready. Existing data was preserved; no accounts were created.");
    }
}
