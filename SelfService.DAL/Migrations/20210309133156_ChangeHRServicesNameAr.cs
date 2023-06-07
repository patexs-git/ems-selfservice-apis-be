using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeHRServicesNameAr : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("99be2f6f-8d08-491f-8dca-523db1e2df4f"),
                column: "NameAr",
                value: "خدمات رأس المال البشري");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("99be2f6f-8d08-491f-8dca-523db1e2df4f"),
                column: "NameAr",
                value: "خدمات الموارد البشرية");
        }
    }
}
