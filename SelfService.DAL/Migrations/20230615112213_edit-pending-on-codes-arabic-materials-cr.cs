using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editpendingoncodesarabicmaterialscr : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c511c4e-98b3-40cd-b474-2000d0a28bd0"),
                column: "NameAr",
                value: "فريق الأمن");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c511c4e-98b3-40cd-b474-2000d0a28bd0"),
                column: "NameAr",
                value: "Security Pool");
        }
    }
}
