using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class fixJobOfferLocalizationPendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8d5f1922-80e7-4cba-b905-febb732c9242"),
                column: "NameAr",
                value: "Human Capital Business Partner GM");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8d5f1922-80e7-4cba-b905-febb732c9242"),
                column: "NameAr",
                value: "Security Pool");
        }
    }
}
