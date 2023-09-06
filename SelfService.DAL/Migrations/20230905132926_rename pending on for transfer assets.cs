using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class renamependingonfortransferassets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a8d7cea4-ad53-41c5-9173-9d24d2da31b9"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "عمليات التقنية – تسليم الأصول", "IT Operation – Asset Delivery" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a8d7cea4-ad53-41c5-9173-9d24d2da31b9"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تسليم أصول تكنولوجيا المعلومات", "IT Asset Delivery" });
        }
    }
}
