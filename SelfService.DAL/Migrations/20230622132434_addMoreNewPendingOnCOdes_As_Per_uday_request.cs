using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addMoreNewPendingOnCOdes_As_Per_uday_request : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("c726169c-3796-4e7c-bba4-98384a13e4eb"), "فريق تنفيذ امتياز العمليات الأمنية", "Security Operation Privilege Execution Team", "ExecutionTeam_Sec_Operation_Privilege" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c726169c-3796-4e7c-bba4-98384a13e4eb"));
        }
    }
}
