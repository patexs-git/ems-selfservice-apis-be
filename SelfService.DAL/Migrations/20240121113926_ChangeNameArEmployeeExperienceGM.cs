using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeNameArEmployeeExperienceGM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2a554125-4f56-4b5a-b616-4770f51bc7c4"),
                column: "NameAr",
                value: "المدير العام لإدارة تجربة الموظف");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2a554125-4f56-4b5a-b616-4770f51bc7c4"),
                column: "NameAr",
                value: "المدير العام لخبرة الموظف");
        }
    }
}
