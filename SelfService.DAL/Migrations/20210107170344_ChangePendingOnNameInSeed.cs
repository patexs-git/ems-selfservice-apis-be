using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangePendingOnNameInSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6eea7d4b-8bbd-7245-bdec-0410111e64db"),
                column: "NameAr",
                value: "عمليات رأس المال البشري");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6eea7d4b-8bbd-7245-bdec-0410111e64db"),
                column: "NameAr",
                value: "فريق الموارد البشريه");
        }
    }
}
