using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class modify_pendingOnCodeFor_OVT : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("45684ef4-9a4c-4798-a930-3b02772549ad"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "موظف الخدمات البشرية", "HR – Employee" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("45684ef4-9a4c-4798-a930-3b02772549ad"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "موظف خدمات الموارد البشرية", "Human Resources Services Employee" });
        }
    }
}
