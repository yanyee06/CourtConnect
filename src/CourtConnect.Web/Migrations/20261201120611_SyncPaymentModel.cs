using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourtConnect.Web.Migrations
{
    /// <inheritdoc />
    public partial class SyncPaymentModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PaymentRecords_RequestKey",
                table: "PaymentRecords");

            migrationBuilder.DropColumn(
                name: "RequestKey",
                table: "PaymentRecords");

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "PaymentRecords",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<string>(
                name: "LastError",
                table: "PaymentRecords",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastError",
                table: "PaymentRecords");

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "PaymentRecords",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestKey",
                table: "PaymentRecords",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecords_RequestKey",
                table: "PaymentRecords",
                column: "RequestKey",
                unique: true);
        }
    }
}
