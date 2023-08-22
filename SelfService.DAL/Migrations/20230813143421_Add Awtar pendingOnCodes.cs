using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddAwtarpendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("cb24a4f9-ee8f-4dbe-9bf4-f749ee10cdaa"), "نائب المحافظ لخدمات اوتار", "Deputy of Awtar", "AwtarDPT" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("cb24a4f9-ee8f-4dbe-9bf4-f759ee10cdaa"), "المحافظ", "Governor", "AwtarGovernor" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cb24a4f9-ee8f-4dbe-9bf4-f749ee10cdaa"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cb24a4f9-ee8f-4dbe-9bf4-f759ee10cdaa"));
        }
    }
}
