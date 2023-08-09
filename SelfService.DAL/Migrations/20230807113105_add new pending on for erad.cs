using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingonforerad : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("cb24a4f9-ee8f-4dbe-9bf4-f739ee10cdaa"), "فريق التنفيذ إيراد", "ERAD Execution Team", "ExecutionTeamERADIssueReporting" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cb24a4f9-ee8f-4dbe-9bf4-f739ee10cdaa"));
        }
    }
}
