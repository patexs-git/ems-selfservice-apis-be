using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class PendingOnCodeFor5303 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("3291b8f0-3c83-4c42-88a5-2987f644f6c8"), "موافقة الأمن والسلامة", "Safety and security approvers", "SafetyAndSecurity" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3291b8f0-3c83-4c42-88a5-2987f644f6c8"));
        }
    }
}
