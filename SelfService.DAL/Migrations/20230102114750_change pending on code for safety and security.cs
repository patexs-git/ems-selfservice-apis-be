using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class changependingoncodeforsafetyandsecurity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3291b8f0-3c83-4c42-88a5-2987f644f6c8"),
                column: "PendingOnCode",
                value: "SafetyAndSecurityApprovers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3291b8f0-3c83-4c42-88a5-2987f644f6c8"),
                column: "PendingOnCode",
                value: "SafetyAndSecurity");
        }
    }
}
