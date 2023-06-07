using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSeniorSafetySecuritySupervisorPendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("75fb9d69-167c-406e-bb63-61254ef4d9ac"), "مشرف أمن السلامة", "Senior Safety Security Supervisor", "SeniorSafetySecuritySupervisor" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("75fb9d69-167c-406e-bb63-61254ef4d9ac"));
        }
    }
}
