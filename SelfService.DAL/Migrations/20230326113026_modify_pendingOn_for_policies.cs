using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class modify_pendingOn_for_policies : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3a94d9ab-d706-462d-8eb1-a29b96e2d5ca"),
                column: "NameAr",
                value: "نائب المحافظ للشؤون القانونية");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3a94d9ab-d706-462d-8eb1-a29b96e2d5ca"),
                column: "NameAr",
                value: "الشؤون القانونية");
        }
    }
}
