using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPendingOnForJIRA : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("d6161118-2b11-4000-86f4-4f3db6afedd6"), "مدير جيرا", "JIRA Administrator Employee", "JiraAdmin" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a6dfabea-eaa1-4362-9674-1780ef329ab4"), "موظف تنفيذ جيرا", "Execution Employee", "JiraExecutionEmp" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a6dfabea-eaa1-4362-9674-1780ef329ab4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d6161118-2b11-4000-86f4-4f3db6afedd6"));
        }
    }
}
