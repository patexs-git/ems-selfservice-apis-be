using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatependingOncodeinternalAudit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f2467d08-4bb0-4249-885a-c68faee053c2"),
                column: "NameAr",
                value: "إدارة المراجعة الداخلية");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f2467d08-4bb0-4249-885a-c68faee053c2"),
                column: "NameAr",
                value: "التدقيق الداخلي");
        }
    }
}
