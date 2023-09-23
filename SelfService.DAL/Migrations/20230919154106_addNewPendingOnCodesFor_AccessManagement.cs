using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNewPendingOnCodesFor_AccessManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a1847c12-258e-40ec-85c6-4377fbffeef1"), " مدير عام تحليل المخاطر", "General Manager - Risk Analytics", "GMRiskAnalytics" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("886ef11c-1675-41ba-83c7-cbe21dbf0cd4"), "فريق تنفيذ تحليلات المخاطر", "Execution Pool – Risk Analytics", "ExecutionPoolRiskAnalytics" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("886ef11c-1675-41ba-83c7-cbe21dbf0cd4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a1847c12-258e-40ec-85c6-4377fbffeef1"));
        }
    }
}
