using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class update_DirectManager_pendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f5e0eabf-145b-4818-9004-9a1c3591bfe9"),
                column: "NameEn",
                value: "Direct Manager");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f5e0eabf-145b-4818-9004-9a1c3591bfe9"),
                column: "NameEn",
                value: "DirectManager");
        }
    }
}
