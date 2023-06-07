using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRequestPendingOnForDevicesRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("ba4d664e-eb68-402c-a082-561f830f34c8"), "عمليات التقنية – تسليم الأصول", "IT Operation – Asset Delivery", "AssetDeliveryGroup" },
                    { new Guid("77f4c69b-a956-43c4-88a6-e92d2f4aecf3"), "إدارة أصول البنية التحتية", "Infrastructure Asset Management", "AssetManagementGroup" },
                    { new Guid("83631369-75a9-404d-bf61-18ee20164716"), "نائب المحافظ", "Vice Governor", "ViceGovernor" },
                    { new Guid("ebfd3f35-efc8-4854-aa33-643d030aa630"), "المدير العام", "General Manager", "GeneralManager" },
                    { new Guid("1417f5d3-3128-4536-a5d7-ad277801c0e1"), "مدير الادارة", "Director", "Director" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1417f5d3-3128-4536-a5d7-ad277801c0e1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("77f4c69b-a956-43c4-88a6-e92d2f4aecf3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("83631369-75a9-404d-bf61-18ee20164716"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ba4d664e-eb68-402c-a082-561f830f34c8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ebfd3f35-efc8-4854-aa33-643d030aa630"));
        }
    }
}
