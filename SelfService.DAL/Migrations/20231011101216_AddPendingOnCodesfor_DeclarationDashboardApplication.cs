using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnCodesfor_DeclarationDashboardApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("f5bde26d-5c8b-444d-afa0-48b570b293e0"), "مالك تطبيق تكنولوجيا المعلومات", "IT Application Owner", "MICROSOFTTEAMSITApplicationOwner" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("c75d9e15-2092-49d0-a3c0-5b69648a6226"), "مالك تطبيق تكنولوجيا المعلومات", "IT Application Owner", "WEBEXITApplicationOwner" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c75d9e15-2092-49d0-a3c0-5b69648a6226"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f5bde26d-5c8b-444d-afa0-48b570b293e0"));
        }
    }
}
