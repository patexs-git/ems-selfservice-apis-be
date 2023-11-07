using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNewPendingOnCods_for_DataAndAnalyticsService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("799aadc6-b227-45b6-bec7-1b6239604ec2"), "منتجات و خدمات البيانات", "Data Products And Services", "DataProductsAndServices" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("035226e8-7f3d-4aa2-a5e5-a699d1fa6a98"), "ذكاء الاعمال", "Business Intelligence", "BusinessIntelligence" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("035226e8-7f3d-4aa2-a5e5-a699d1fa6a98"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("799aadc6-b227-45b6-bec7-1b6239604ec2"));
        }
    }
}
