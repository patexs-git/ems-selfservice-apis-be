using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class add_new_pendingoncodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("d8fd3cb5-9da7-42df-a4bf-7c1c9d238a5c"), "شريك الاعمال", "HRBP", "HRBP" },
                    { new Guid("6e9948cd-a6d5-49cf-b46c-fc1f461d26d3"), "وكيل المحافظ الإدارة الحالية", "Deputy Governor of Current Sector", "DeputyGovernorOfCurrentSector" },
                    { new Guid("1a47cf7b-34e1-493a-b5d9-925e9db24553"), "وكيل النائب للقطاع الجديد", "Deputy Governor of New Sector", "DeputyGovernorOfNewSector" },
                    { new Guid("ba5c9ec5-d805-4b15-8426-04201cf61aa6"), "مدير عام الإدارة الجديدة", "GM of New Sector", "GMOfNewSector" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1a47cf7b-34e1-493a-b5d9-925e9db24553"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6e9948cd-a6d5-49cf-b46c-fc1f461d26d3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ba5c9ec5-d805-4b15-8426-04201cf61aa6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d8fd3cb5-9da7-42df-a4bf-7c1c9d238a5c"));
        }
    }
}
