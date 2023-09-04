using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class add_pendingon_for_IR_CR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("8aeccab2-e59b-4eb2-b4b3-6b885a764a0e"), "نائب المحافظ لتقنية المعلومات والرقمنة", "IT & Digitlizing Vice Governor", "IRITVG" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8aeccab2-e59b-4eb2-b4b3-6b885a764a0e"));
        }
    }
}
