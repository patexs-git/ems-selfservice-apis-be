using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Update_lms_section_head_PendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eec9237e-9d2d-426c-85ee-7263454e18d5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام الأكاديمية", "Academy General Manager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eec9237e-9d2d-426c-85ee-7263454e18d5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "رئيس التدريب", "LMS Section Head" });
        }
    }
}
