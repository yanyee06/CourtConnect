using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourtConnect.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SportTypeRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SportTypeRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    EmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    FailedLoginCount = table.Column<int>(type: "int", nullable: false),
                    LockoutUntilUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PhotoPath = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FacilityRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SportTypeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacilityRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FacilityRecords_SportTypeRecords_SportTypeId",
                        column: x => x.SportTypeId,
                        principalTable: "SportTypeRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FacilityPhotoRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacilityId = table.Column<int>(type: "int", nullable: false),
                    Path = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AltText = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacilityPhotoRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FacilityPhotoRecords_FacilityRecords_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "FacilityRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FacilitySlotRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacilityId = table.Column<int>(type: "int", nullable: false),
                    StartUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EndUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    BlockReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacilitySlotRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FacilitySlotRecords_FacilityRecords_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "FacilityRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BookingRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    FacilitySlotId = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    HoldExpiresAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CancelledAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingRecords_FacilitySlotRecords_FacilitySlotId",
                        column: x => x.FacilitySlotId,
                        principalTable: "FacilitySlotRecords",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingRecords_UserRecords_UserId",
                        column: x => x.UserId,
                        principalTable: "UserRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CheckInRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    CheckedInByUserId = table.Column<int>(type: "int", nullable: false),
                    CheckedInAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckInRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CheckInRecords_BookingRecords_BookingId",
                        column: x => x.BookingId,
                        principalTable: "BookingRecords",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CheckInRecords_UserRecords_CheckedInByUserId",
                        column: x => x.CheckedInByUserId,
                        principalTable: "UserRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PaymentRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    ProviderReference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PaidAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentRecords_BookingRecords_BookingId",
                        column: x => x.BookingId,
                        principalTable: "BookingRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SlotAllocationRecords",
                columns: table => new
                {
                    FacilitySlotId = table.Column<int>(type: "int", nullable: false),
                    BookingId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlotAllocationRecords", x => x.FacilitySlotId);
                    table.ForeignKey(
                        name: "FK_SlotAllocationRecords_BookingRecords_BookingId",
                        column: x => x.BookingId,
                        principalTable: "BookingRecords",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SlotAllocationRecords_FacilitySlotRecords_FacilitySlotId",
                        column: x => x.FacilitySlotId,
                        principalTable: "FacilitySlotRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RefundRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ProviderReference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefundRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefundRecords_PaymentRecords_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "PaymentRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingRecords_FacilitySlotId",
                table: "BookingRecords",
                column: "FacilitySlotId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingRecords_UserId",
                table: "BookingRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CheckInRecords_BookingId",
                table: "CheckInRecords",
                column: "BookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CheckInRecords_CheckedInByUserId",
                table: "CheckInRecords",
                column: "CheckedInByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FacilityPhotoRecords_FacilityId",
                table: "FacilityPhotoRecords",
                column: "FacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_FacilityRecords_SportTypeId",
                table: "FacilityRecords",
                column: "SportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FacilitySlotRecords_FacilityId_StartUtc",
                table: "FacilitySlotRecords",
                columns: new[] { "FacilityId", "StartUtc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecords_BookingId",
                table: "PaymentRecords",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecords_ProviderReference",
                table: "PaymentRecords",
                column: "ProviderReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefundRecords_PaymentId",
                table: "RefundRecords",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_SlotAllocationRecords_BookingId",
                table: "SlotAllocationRecords",
                column: "BookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRecords_Email",
                table: "UserRecords",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CheckInRecords");

            migrationBuilder.DropTable(
                name: "FacilityPhotoRecords");

            migrationBuilder.DropTable(
                name: "RefundRecords");

            migrationBuilder.DropTable(
                name: "SlotAllocationRecords");

            migrationBuilder.DropTable(
                name: "PaymentRecords");

            migrationBuilder.DropTable(
                name: "BookingRecords");

            migrationBuilder.DropTable(
                name: "FacilitySlotRecords");

            migrationBuilder.DropTable(
                name: "UserRecords");

            migrationBuilder.DropTable(
                name: "FacilityRecords");

            migrationBuilder.DropTable(
                name: "SportTypeRecords");
        }
    }
}
