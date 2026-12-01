using System.Text.Json;
using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=CourtConnectSchemaCheck;Integrated Security=true")
    .Options;
using var db = new ApplicationDbContext(options);
var entities = db.Model.GetEntityTypes().ToArray();
void Check(bool value, string message)
{
    if (!value) throw new Exception(message);
    Console.WriteLine("PASS: " + message);
}
Check(entities.Length == 13, "13 intended entities mapped");
Check(!entities.SelectMany(e => e.GetProperties()).Any(p => p.IsShadowProperty()), "No unexpected shadow columns");
Check(entities.SelectMany(e => e.GetForeignKeys()).All(f => f.DeleteBehavior == DeleteBehavior.NoAction), "Historical records protected from cascade deletion");
var allocation = db.Model.FindEntityType(typeof(SlotAllocation))!;
Check(allocation.FindPrimaryKey()!.Properties.Single().Name == "FacilitySlotId", "Only one active allocation per slot");
Check(allocation.GetIndexes().Any(i => i.IsUnique && i.Properties.Single().Name == "BookingId"), "One slot per booking allocation");
var slot = db.Model.FindEntityType(typeof(FacilitySlot))!;
Check(slot.GetIndexes().Any(i => i.IsUnique && string.Join(",",i.Properties.Select(p => p.Name)) == "FacilityId,StartUtc"), "Facility/start pair is unique");
foreach (var type in new[] { typeof(CheckIn), typeof(Refund), typeof(PaymentEvent), typeof(AccountToken), typeof(BookingNotification) })
    Check(db.Model.FindEntityType(type)!.GetIndexes().Any(i => i.IsUnique), type.Name + " deduplication index exists");
Check(db.Model.FindEntityType(typeof(Payment))!.FindProperty("ProviderReference")!.IsNullable, "Payment can be saved before provider reference arrives");
Check(entities.SelectMany(e => e.GetProperties()).Where(p => p.ClrType == typeof(decimal)).All(p => p.GetColumnType() == "decimal(10,2)"), "Money uses decimal(10,2)");
Check(!db.Database.HasPendingModelChanges(), "Migration snapshot matches models");
var ddl = db.Database.GenerateCreateScript();
Check(!ddl.Contains("FacilitySlotId1"), "SQL has no unintended alternate slot FK");
var schema = entities.OrderBy(e => e.GetTableName()).Select(e => new
{
    entity = e.ClrType.Name,
    table = e.GetTableName(),
    columns = e.GetProperties().Select(p => new
    {
        name = p.Name, sqlType = p.GetColumnType(), nullable = p.IsNullable,
        primaryKey = p.IsPrimaryKey(), concurrency = p.IsConcurrencyToken,
        foreignKey = p.GetContainingForeignKeys().Select(f => f.PrincipalEntityType.ClrType.Name).ToArray()
    }),
    indexes = e.GetIndexes().Select(i => new { fields = i.Properties.Select(p => p.Name), unique = i.IsUnique }),
    relationships = e.GetForeignKeys().Select(f => new { fields = f.Properties.Select(p => p.Name), target = f.PrincipalEntityType.ClrType.Name })
});
if (args.Length == 1) File.WriteAllText(args[0], JsonSerializer.Serialize(schema, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine("Schema checks complete. No database connection or migration execution was attempted.");
