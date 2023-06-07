using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeCPUtoCPU : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ConsoleGroups",
                keyColumn: "Id",
                keyValue: new Guid("1f861966-7295-4a9f-9ae6-eb9b1aa61ece"),
                column: "NameEn",
                value: "Central Processing Unit Level-2 (CPU L2) Support");

            migrationBuilder.UpdateData(
                table: "ConsoleGroups",
                keyColumn: "Id",
                keyValue: new Guid("760314f6-1419-4704-921d-51077f6c571a"),
                column: "NameEn",
                value: "Central Processing Unit (CPU)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ConsoleGroups",
                keyColumn: "Id",
                keyValue: new Guid("1f861966-7295-4a9f-9ae6-eb9b1aa61ece"),
                column: "NameEn",
                value: "Central Processing Unit Level-2 {CPU L2) Support");

            migrationBuilder.UpdateData(
                table: "ConsoleGroups",
                keyColumn: "Id",
                keyValue: new Guid("760314f6-1419-4704-921d-51077f6c571a"),
                column: "NameEn",
                value: "Central Processing Unit {CPU)");
        }
    }
}
