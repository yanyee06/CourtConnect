using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourtConnect.Web.Migrations
{
    /// <inheritdoc />
    public partial class FinalizeDatabaseV1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Stop before changing structure if existing data violates the v1 contract.
            migrationBuilder.Sql(@"
IF EXISTS (SELECT Name FROM SportTypeRecords GROUP BY Name HAVING COUNT(*) > 1)
    THROW 51000, 'Duplicate sport names. Review existing data before applying v1.', 1;
IF EXISTS (SELECT Name FROM FacilityRecords GROUP BY Name HAVING COUNT(*) > 1)
    THROW 51000, 'Duplicate facility names. Review existing data before applying v1.', 1;
IF EXISTS (SELECT PaymentId FROM RefundRecords GROUP BY PaymentId HAVING COUNT(*) > 1)
    THROW 51000, 'Multiple refunds for a payment. Review existing data before applying v1.', 1;
IF EXISTS (SELECT ProviderReference FROM RefundRecords WHERE ProviderReference IS NOT NULL AND ProviderReference <> '' GROUP BY ProviderReference HAVING COUNT(*) > 1)
    THROW 51000, 'Duplicate refund references. Review existing data before applying v1.', 1;
");
            migrationBuilder.DropIndex(
                name: "IX_RefundRecords_PaymentId",
                table: "RefundRecords");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRecords_ProviderReference",
                table: "PaymentRecords");

            migrationBuilder.AddColumn<int>(
                name: "SecurityVersion",
                table: "UserRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CompletedAtUtc",
                table: "RefundRecords",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastError",
                table: "RefundRecords",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "RefundRecords",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestKey",
                table: "RefundRecords",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "RefundRecords",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderReference",
                table: "PaymentRecords",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "PaymentRecords",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RequestKey",
                table: "PaymentRecords",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                table: "BookingRecords",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CheckInTokenHash",
                table: "BookingRecords",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccountTokenRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Purpose = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UsedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTokenRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountTokenRecords_UserRecords_UserId",
                        column: x => x.UserId,
                        principalTable: "UserRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BookingNotificationRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    RecipientEmail = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    ScheduledAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SentAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Attempts = table.Column<int>(type: "int", nullable: false),
                    LeaseUntilUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastError = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingNotificationRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingNotificationRecords_BookingRecords_BookingId",
                        column: x => x.BookingId,
                        principalTable: "BookingRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PaymentEventRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EventReference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReceivedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ProcessedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentEventRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentEventRecords_PaymentRecords_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "PaymentRecords",
                        principalColumn: "Id");
                });

            // Backfill distinct request IDs BEFORE creating their unique indexes.
            migrationBuilder.Sql(@"
UPDATE PaymentRecords SET RequestKey = NEWID();
UPDATE RefundRecords SET RequestKey = NEWID();
UPDATE PaymentRecords SET Provider = 'Legacy' WHERE Provider = '';
UPDATE PaymentRecords SET ProviderReference = NULL WHERE ProviderReference = '';
UPDATE RefundRecords SET ProviderReference = NULL WHERE ProviderReference = '';
");

            migrationBuilder.CreateIndex(
                name: "IX_SportTypeRecords_Name",
                table: "SportTypeRecords",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefundRecords_PaymentId",
                table: "RefundRecords",
                column: "PaymentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefundRecords_ProviderReference",
                table: "RefundRecords",
                column: "ProviderReference",
                unique: true,
                filter: "[ProviderReference] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RefundRecords_RequestKey",
                table: "RefundRecords",
                column: "RequestKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecords_ProviderReference",
                table: "PaymentRecords",
                column: "ProviderReference",
                unique: true,
                filter: "[ProviderReference] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecords_RequestKey",
                table: "PaymentRecords",
                column: "RequestKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FacilityRecords_Name",
                table: "FacilityRecords",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookingRecords_CheckInTokenHash",
                table: "BookingRecords",
                column: "CheckInTokenHash",
                unique: true,
                filter: "[CheckInTokenHash] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTokenRecords_TokenHash",
                table: "AccountTokenRecords",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountTokenRecords_UserId",
                table: "AccountTokenRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingNotificationRecords_BookingId_Kind",
                table: "BookingNotificationRecords",
                columns: new[] { "BookingId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEventRecords_PaymentId",
                table: "PaymentEventRecords",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEventRecords_Provider_EventReference",
                table: "PaymentEventRecords",
                columns: new[] { "Provider", "EventReference" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountTokenRecords");

            migrationBuilder.DropTable(
                name: "BookingNotificationRecords");

            migrationBuilder.DropTable(
                name: "PaymentEventRecords");

            migrationBuilder.DropIndex(
                name: "IX_SportTypeRecords_Name",
                table: "SportTypeRecords");

            migrationBuilder.DropIndex(
                name: "IX_RefundRecords_PaymentId",
                table: "RefundRecords");

            migrationBuilder.DropIndex(
                name: "IX_RefundRecords_ProviderReference",
                table: "RefundRecords");

            migrationBuilder.DropIndex(
                name: "IX_RefundRecords_RequestKey",
                table: "RefundRecords");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRecords_ProviderReference",
                table: "PaymentRecords");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRecords_RequestKey",
                table: "PaymentRecords");

            migrationBuilder.DropIndex(
                name: "IX_FacilityRecords_Name",
                table: "FacilityRecords");

            migrationBuilder.DropIndex(
                name: "IX_BookingRecords_CheckInTokenHash",
                table: "BookingRecords");

            migrationBuilder.DropColumn(
                name: "SecurityVersion",
                table: "UserRecords");

            migrationBuilder.DropColumn(
                name: "CompletedAtUtc",
                table: "RefundRecords");

            migrationBuilder.DropColumn(
                name: "LastError",
                table: "RefundRecords");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "RefundRecords");

            migrationBuilder.DropColumn(
                name: "RequestKey",
                table: "RefundRecords");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "RefundRecords");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "PaymentRecords");

            migrationBuilder.DropColumn(
                name: "RequestKey",
                table: "PaymentRecords");

            migrationBuilder.DropColumn(
                name: "CancellationReason",
                table: "BookingRecords");

            migrationBuilder.DropColumn(
                name: "CheckInTokenHash",
                table: "BookingRecords");

            migrationBuilder.AlterColumn<string>(
                name: "ProviderReference",
                table: "PaymentRecords",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefundRecords_PaymentId",
                table: "RefundRecords",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecords_ProviderReference",
                table: "PaymentRecords",
                column: "ProviderReference",
                unique: true);
        }
    }
}
