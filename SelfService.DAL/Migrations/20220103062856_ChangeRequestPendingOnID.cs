using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeRequestPendingOnID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6388f213-79e4-455a-8d87-b8a6e1a2b7e9"),
                column: "NameAr",
                value: "مهندس بنية تحتية رئيسي مختص");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6388f213-79e4-455a-8d87-b8a6e1a2b7e9"),
                column: "NameAr",
                value: "مهندس البنية التحتية المخضرم");
        }
    }
}
