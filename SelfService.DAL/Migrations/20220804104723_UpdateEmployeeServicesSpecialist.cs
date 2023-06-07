using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateEmployeeServicesSpecialist : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("29897073-512d-47c1-8cc0-10da6be0a40a"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اخصائي خدمات الموظفين", "Employee Services Specialist" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("29897073-512d-47c1-8cc0-10da6be0a40a"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "عمليات رأس المال البشري", "HR Team" });
        }
    }
}
