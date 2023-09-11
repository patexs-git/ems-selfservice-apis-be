using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Test : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام التطبيقات الأساسية", "Core Impacted Applications GM" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"),
                column: "NameAr",
                value: "فريق طلبات التغيير");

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
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام", "General Manager" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"),
                column: "NameAr",
                value: "فريق الطلب");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eec9237e-9d2d-426c-85ee-7263454e18d5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "رئيس التدريب", "LMS Section Head" });
        }
    }
}
