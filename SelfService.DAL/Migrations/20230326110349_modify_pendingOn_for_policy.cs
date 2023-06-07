using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class modify_pendingOn_for_policy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3982b2a3-72ef-4710-8423-515ffcb67b96"),
                column: "NameAr",
                value: "مدير قسم المكافآت الشاملة و إدارة المواهب");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3982b2a3-72ef-4710-8423-515ffcb67b96"),
                column: "NameAr",
                value: "مدير قسم إدارة المكافآت الشاملة و السياسات");
        }
    }
}
