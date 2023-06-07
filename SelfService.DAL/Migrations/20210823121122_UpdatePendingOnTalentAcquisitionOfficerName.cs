using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdatePendingOnTalentAcquisitionOfficerName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2da562e0-adca-4493-8f2e-a73370bd90dd"),
                column: "NameAr",
                value: "مسؤول استقطاب الكفاءات و المهارات");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2da562e0-adca-4493-8f2e-a73370bd90dd"),
                column: "NameAr",
                value: "مسئول استقطاب الكفاءات و المهارات");
        }
    }
}
