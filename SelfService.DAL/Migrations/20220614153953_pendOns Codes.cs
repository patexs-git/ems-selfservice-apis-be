using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class pendOnsCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ac8c09c5-d56a-414f-9cb7-c7a220d516a6"));

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("30809411-7047-41a4-9344-06df51748284"), "الإدارة العامة للبيانات والتحليل", "General Department of Data and Analysis", "GeneralDepartmentDataAnalysis" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("30809411-7047-41a4-9344-06df51748284"));

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("ac8c09c5-d56a-414f-9cb7-c7a220d516a6"), "الإدارة العامة للبيانات والتحليل", "General Department of Data and Analysis", "GeneralDepartmentDataAnalysis" });
        }
    }
}
