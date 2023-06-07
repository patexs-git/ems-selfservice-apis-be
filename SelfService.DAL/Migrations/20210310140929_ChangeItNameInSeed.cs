using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeItNameInSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1"),
                column: "NameEn",
                value: "IT Help Desk");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1"),
                column: "NameEn",
                value: "IT Service Desk");
        }
    }
}
