using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeNameArForCABChairmanAndCABMember : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("109e55c0-7944-49a8-bdac-459d34970c34"),
                column: "NameAr",
                value: "عضو لجنة التغيير CAB");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5daef414-f55a-4bdd-a776-78659900fd9d"),
                column: "NameAr",
                value: "مدير لجنة التغيير CAB");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("109e55c0-7944-49a8-bdac-459d34970c34"),
                column: "NameAr",
                value: "عضو المجلس الاستشاري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5daef414-f55a-4bdd-a776-78659900fd9d"),
                column: "NameAr",
                value: "مدير المجلس الاستشاري للتغيير");
        }
    }
}
