namespace CourtConnect.Web.Models;
public static class Roles
{
    public const string Admin = "Admin";
    public const string Member = "Member";
}
// Persisted integers: never reorder or reuse values after migrations are applied.
public enum BookingStatus { PendingPayment = 0, Confirmed = 1, Cancelled = 2, Expired = 3, Completed = 4, NoShow = 5 }
public enum PaymentStatus { Pending = 0, Succeeded = 1, Failed = 2, PartiallyRefunded = 3, Refunded = 4 }
// PartiallyRefunded is reserved for v0.1 compatibility; v1.0 only allows full refunds.
public enum RefundStatus { Pending = 0, Succeeded = 1, Failed = 2 }
public enum AccountTokenPurpose { VerifyEmail = 0, ResetPassword = 1 }
public enum NotificationKind { Confirmation = 0, Cancellation = 1, Reminder = 2 }
public enum NotificationStatus { Pending = 0, Sent = 1, Failed = 2, Skipped = 3 }
