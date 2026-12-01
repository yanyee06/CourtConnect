using CourtConnect.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CourtConnect.Web.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> UserRecords => Set<User>();
    public DbSet<SportType> SportTypeRecords => Set<SportType>();
    public DbSet<Facility> FacilityRecords => Set<Facility>();
    public DbSet<FacilityPhoto> FacilityPhotoRecords => Set<FacilityPhoto>();
    public DbSet<FacilitySlot> FacilitySlotRecords => Set<FacilitySlot>();
    public DbSet<Booking> BookingRecords => Set<Booking>();
    public DbSet<SlotAllocation> SlotAllocationRecords => Set<SlotAllocation>();
    public DbSet<Payment> PaymentRecords => Set<Payment>();
    public DbSet<Refund> RefundRecords => Set<Refund>();
    public DbSet<CheckIn> CheckInRecords => Set<CheckIn>();
    public DbSet<AccountToken> AccountTokenRecords => Set<AccountToken>();
    public DbSet<BookingNotification> BookingNotificationRecords => Set<BookingNotification>();
    public DbSet<PaymentEvent> PaymentEventRecords => Set<PaymentEvent>();
}
