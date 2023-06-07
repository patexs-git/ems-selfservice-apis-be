using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class pendingonNew : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("82ada782-0071-4f84-8938-10fc013a05db"), "خبرة الموظف", "Employee Experience", "EmployeeExperience" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("2a554125-4f56-4b5a-b616-4770f51bc7c4"), "المدير العام لخبرة الموظف", "Employee Experience GM", "EmployeeExperienceGM" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2a554125-4f56-4b5a-b616-4770f51bc7c4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("82ada782-0071-4f84-8938-10fc013a05db"));
        }
    }
}
