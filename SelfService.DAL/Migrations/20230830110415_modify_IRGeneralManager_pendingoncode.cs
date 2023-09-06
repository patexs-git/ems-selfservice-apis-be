using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class modify_IRGeneralManager_pendingoncode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام التطبيقات الأساسية", "Core Applications General Manager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام", "General Manager" });
        }
    }
}
