using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editHRISnames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ffc3ee2d-ebb3-46bf-b7d1-92a8781f05a9"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أنظمة رأس المال البشري وضمان الجودة", "HRIS" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ffc3ee2d-ebb3-46bf-b7d1-92a8781f05a9"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أنظمة رأس المال لبشري و ضمان الجودة", "Human capital systems and quality assurance " });
        }
    }
}
