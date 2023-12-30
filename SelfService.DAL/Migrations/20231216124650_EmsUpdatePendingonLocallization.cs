using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EmsUpdatePendingonLocallization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5c9439e3-0731-42c9-809d-9a06ab4a39c7"),
                column: "NameEn",
                value: "GM of Current Business Unit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5c9439e3-0731-42c9-809d-9a06ab4a39c7"),
                column: "NameEn",
                value: "GM of Current Department");
        }
    }
}
