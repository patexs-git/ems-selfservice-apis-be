using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingOnHRIS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("ffc3ee2d-ebb3-46bf-b7d1-92a8781f05a9"), "أنظمة رأس المال لبشري و ضمان الجودة", "Human capital systems and quality assurance ", "HRIS" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ffc3ee2d-ebb3-46bf-b7d1-92a8781f05a9"));
        }
    }
}
