using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingonforassets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("dab1f172-128c-4331-8974-5c8b68addf41"), "إدارة أصول البنية التحتية", "Infrastructure Asset Management", "InfrastructureAssetManagement" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a8d7cea4-ad53-41c5-9173-9d24d2da31b9"), "تسليم أصول تكنولوجيا المعلومات", "IT Asset Delivery", "ITAssetDelivery" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a8d7cea4-ad53-41c5-9173-9d24d2da31b9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dab1f172-128c-4331-8974-5c8b68addf41"));
        }
    }
}
