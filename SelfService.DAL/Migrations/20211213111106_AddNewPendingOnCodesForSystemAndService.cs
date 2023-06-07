using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPendingOnCodesForSystemAndService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0afd2798-d8cd-4565-aa86-a491136f06dc"), "مدير البنية التحتية وادارة الأنظمة", "Infrastructure and Systems Management Manager", "InfrastructureAndSystemMgmtManager" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6388f213-79e4-455a-8d87-b8a6e1a2b7e9"), "مهندس البنية التحتية المخضرم", "Seasoned Infrastructure Lead Engineer", "SeasonedInfrastructureLeadEngineer" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0afd2798-d8cd-4565-aa86-a491136f06dc"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6388f213-79e4-455a-8d87-b8a6e1a2b7e9"));
        }
    }
}
