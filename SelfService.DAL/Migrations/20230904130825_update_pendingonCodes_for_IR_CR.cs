using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class update_pendingonCodes_for_IR_CR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
                column: "NameEn",
                value: "Core Impacted Applications GM");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"),
                column: "NameAr",
                value: "فريق طلبات التغيير");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
                column: "NameEn",
                value: "Core Applications General Manager");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"),
                column: "NameAr",
                value: "فريق الطلب");
        }
    }
}
