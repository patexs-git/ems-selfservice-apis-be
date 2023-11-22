using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class renamependingonnameforAssigneeUserDataAnalytics : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("51c68a85-6bba-4b21-87c5-33c1cea3dfe9"),
                column: "NameEn",
                value: "Data Owner");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("51c68a85-6bba-4b21-87c5-33c1cea3dfe9"),
                column: "NameEn",
                value: "Assignee User");
        }
    }
}
