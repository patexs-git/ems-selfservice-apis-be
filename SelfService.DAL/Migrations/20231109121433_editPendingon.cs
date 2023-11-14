using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editPendingon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("035226e8-7f3d-4aa2-a5e5-a699d1fa6a98"),
                column: "NameAr",
                value: "ذكاء الأعمال");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("035226e8-7f3d-4aa2-a5e5-a699d1fa6a98"),
                column: "NameAr",
                value: "ذكاء الاعمال");
        }
    }
}
