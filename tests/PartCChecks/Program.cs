using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using CourtConnect.Web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Hosting;

var clock = new TestClock(new DateTimeOffset(2026, 11, 12, 0, 0, 0, TimeSpan.Zero));
var policy = new BookingPolicy(Options.Create(new BookingRules()), clock);
var facility = new Facility { Id = 1, IsActive = true, HourlyRate = 25 };
FacilitySlot Slot(DateTimeOffset start) => new() { StartUtc = start, EndUtc = start.AddHours(1), FacilityId = 1 };
void Pass(bool condition, string name) { if (!condition) throw new Exception(name); Console.WriteLine("PASS: " + name); }
void Reject(Action action, string name)
{
    try { action(); } catch (BookingException) { Console.WriteLine("PASS: " + name); return; }
    throw new Exception("Expected rejection: " + name);
}
policy.ValidateSlot(Slot(clock.Now.AddHours(1)), facility);
Pass(true, "Exactly 60 minutes ahead is accepted");
Reject(() => policy.ValidateSlot(Slot(clock.Now), facility), "Started/too-soon session rejected");
Reject(() => policy.ValidateSlot(Slot(clock.Now.AddMinutes(90)), facility), "Non-hourly start rejected");
Reject(() => policy.ValidateSlot(Slot(clock.Now.AddDays(14).AddHours(1)), facility), "Day 15 rejected");
policy.ValidateSlot(Slot(clock.Now.AddDays(13).AddHours(1)), facility);
Pass(true, "Day 14 accepted");
var invalid = Slot(clock.Now.AddHours(1)); invalid.EndUtc = invalid.StartUtc.AddHours(2);
Reject(() => policy.ValidateSlot(invalid, facility), "Two-hour slot rejected");
var blocked = Slot(clock.Now.AddHours(1)); blocked.IsBlocked = true;
Reject(() => policy.ValidateSlot(blocked, facility), "Maintenance slot rejected");
facility.IsActive = false; Reject(() => policy.ValidateSlot(Slot(clock.Now.AddHours(1)), facility), "Inactive facility rejected"); facility.IsActive = true;
Reject(() => policy.ValidateSlot(Slot(clock.Now.AddHours(14)), facility), "22:00 start rejected");
var confirmed = new Booking { Status = BookingStatus.Confirmed };
Pass(policy.CanCancel(confirmed, Slot(clock.Now.AddHours(24))), "Exactly 24h cancellation accepted");
Pass(!policy.CanCancel(confirmed, Slot(clock.Now.AddHours(24).AddTicks(-1))), "Under 24h cancellation rejected");
Pass(!policy.CanCancel(new Booking { Status = BookingStatus.PendingPayment, HoldExpiresAtUtc = clock.Now }, Slot(clock.Now.AddDays(1))), "Expired hold cannot be cancelled as active");
Pass(BookingPolicy.LocalStart(new DateOnly(2026,11,12)).ToUniversalTime() == new DateTimeOffset(2026,11,11,16,0,0,TimeSpan.Zero), "Malaysia date boundary converts correctly");

if (!args.Contains("--sql"))
{
    Console.WriteLine("Policy checks complete. To run real database/service/mail checks on Windows: dotnet run --project tests/PartCChecks -- --sql");
    return;
}
if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("SQL integration checks require Windows LocalDB.");
var folder = Path.Combine(Path.GetTempPath(), "CourtConnectPartC_" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(folder);
var name = Path.GetFileName(folder);
var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer($@"Server=(LocalDB)\MSSQLLocalDB;Database={name};AttachDbFilename={Path.Combine(folder,"tests.mdf")};Integrated Security=true;TrustServerCertificate=true").Options;
ApplicationDbContext Db() => new(options);
BookingService Service(ApplicationDbContext db) => new(db, policy);
var memberId = 0; var otherId = 0; var courtId = 0;
await using (var db = Db())
{
    await db.Database.MigrateAsync();
    var type = new SportType { Name = "Test badminton" };
    var court = new Facility { Name = "Test court", Description = "Isolated test data", SportType = type, HourlyRate = 25 };
    var member = new User { Name = "Member A", Email = "a@example.test", PasswordHash = "test fixture, never used for login", EmailVerified = true };
    var other = new User { Name = "Member B", Email = "b@example.test", PasswordHash = "test fixture, never used for login", EmailVerified = true };
    db.AddRange(court, member, other); await db.SaveChangesAsync(); memberId = member.Id; otherId = other.Id; courtId = court.Id;
}
async Task<int> NewSlot(int day, int hour = 10)
{
    await using var db = Db(); var local = new DateTimeOffset(2026,11,day,hour,0,0,TimeSpan.FromHours(8)).ToUniversalTime();
    var slot = Slot(local); slot.FacilityId = courtId; db.Add(slot); await db.SaveChangesAsync(); return slot.Id;
}
async Task<Booking> Create(int slotId, int? userId = null)
{ await using var db = Db(); return await Service(db).CreateAsync(userId ?? memberId, slotId); }
async Task ExpectFailure(Func<Task> action, string label)
{ try { await action(); } catch (BookingException) { Console.WriteLine("PASS: " + label); return; } throw new Exception("Expected rejection: " + label); }
async Task AddPayment(int bookingId, string reference)
{ await using var db=Db(); db.Add(new Payment { BookingId=bookingId, ProviderReference=reference, Amount=25 }); await db.SaveChangesAsync(); }

var firstSlot = await NewSlot(14);
var first = await Create(firstSlot);
Pass(first.TotalAmount==25 && first.Status==BookingStatus.PendingPayment, "Price calculated server-side and booking pending");
await ExpectFailure(async()=>{await Create(firstSlot,otherId);}, "Second user cannot take occupied slot");
await ExpectFailure(async()=>{await using var db=Db();await Service(db).CancelAsync(otherId,first.Id);}, "Non-owner cannot cancel");
await using(var db=Db()) await Service(db).CancelAsync(memberId,first.Id);
var replacement=await Create(firstSlot);
Pass(replacement.Id!=first.Id,"Cancelled slot can be rebooked with history retained");
clock.Now=clock.Now.AddMinutes(11);
await using(var db=Db()) await Service(db).ExpireHoldsAsync();
await using(var db=Db()) Pass(!await db.SlotAllocationRecords.AnyAsync(a=>a.BookingId==replacement.Id),"Expired hold released");
clock.Now=new DateTimeOffset(2026,11,12,0,0,0,TimeSpan.Zero);
var paid=await Create(await NewSlot(15)); await AddPayment(paid.Id,"pay-ok");
await using(var db=Db()) await Service(db).ConfirmVerifiedPaymentAsync("evt-1","pay-ok",25,"MYR");
await using(var db=Db()) await Service(db).ConfirmVerifiedPaymentAsync("evt-1","pay-ok",25,"MYR");
await using(var db=Db())
{
 Pass((await db.BookingRecords.FindAsync(paid.Id))!.Status==BookingStatus.Confirmed,"Valid payment confirms booking");
 Pass(await db.PaymentEventRecords.CountAsync(e=>e.EventReference=="evt-1")==1,"Duplicate callback deduplicated");
 Pass(await db.BookingNotificationRecords.CountAsync(n=>n.BookingId==paid.Id)==2,"Confirmation and future reminder queued");
}
await using(var db=Db()) await Service(db).CancelAsync(memberId,paid.Id);
await using(var db=Db()) await Service(db).CancelAsync(memberId,paid.Id);
await using(var db=Db()) Pass(await db.RefundRecords.CountAsync(r=>r.Payment.BookingId==paid.Id)==1,"Cancellation queues one full refund, repeated cancel safe");
var wrong=await Create(await NewSlot(16));await AddPayment(wrong.Id,"pay-wrong");
await ExpectFailure(async()=>{await using var db=Db();await Service(db).ConfirmVerifiedPaymentAsync("evt-wrong","pay-wrong",1,"MYR");},"Wrong amount rejected");
var late=await Create(await NewSlot(17));await AddPayment(late.Id,"pay-late");clock.Now=clock.Now.AddMinutes(11);
await using(var db=Db()) await Service(db).ConfirmVerifiedPaymentAsync("evt-late","pay-late",25,"MYR");
await using(var db=Db())
{
 Pass((await db.BookingRecords.FindAsync(late.Id))!.Status==BookingStatus.Expired,"Late payment never restores booking");
 Pass(await db.RefundRecords.AnyAsync(r=>r.Payment.BookingId==late.Id),"Late payment queued for refund");
}
await using(var db=Db())
{
 var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> { ["BookingEmail:Mode"]="Pickup",["BookingEmail:From"]="no-reply@courtconnect.test" }).Build();
 await new BookingMailService(db,policy,config,new TestEnvironment(folder),NullLogger<BookingMailService>.Instance).SendDueAsync(CancellationToken.None);
 Pass(Directory.Exists(Path.Combine(folder,"App_Data","mail"))&&Directory.GetFiles(Path.Combine(folder,"App_Data","mail"),"*.eml").Length>0,"Local email pickup files written; no real email sent");
}
Console.WriteLine("SQL checks complete. Isolated test database retained for inspection: " + folder);

class TestClock(DateTimeOffset value) : TimeProvider { public DateTimeOffset Now { get; set; }=value;public override DateTimeOffset GetUtcNow()=>Now; }
class TestEnvironment(string root) : IWebHostEnvironment
{
 public string EnvironmentName{get;set;}="Development";public string ApplicationName{get;set;}="PartCChecks";
 public string ContentRootPath{get;set;}=root;public IFileProvider ContentRootFileProvider{get;set;}=new NullFileProvider();
 public string WebRootPath{get;set;}=root;public IFileProvider WebRootFileProvider{get;set;}=new NullFileProvider();
}
