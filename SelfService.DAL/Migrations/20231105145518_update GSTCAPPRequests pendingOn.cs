using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateGSTCAPPRequestspendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0a1b74de-7921-4adb-acd6-0a7f92e587b5"),
                column: "NameEn",
                value: "Compliance Review");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0a1b74de-7921-4adb-acd6-0a7f92e587b5"),
                column: "NameEn",
                value: "Commitment Review");
        }
    }
}
