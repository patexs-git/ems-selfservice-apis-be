using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class removeNamfrom_SafetyAndSecurity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("22e9dcd6-6ed6-4c54-8543-a56031bcff44"),
                column: "NameEn",
                value: "Safety and Security");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("22e9dcd6-6ed6-4c54-8543-a56031bcff44"),
                column: "NameEn",
                value: "Safety and Security nam");
        }
    }
}
