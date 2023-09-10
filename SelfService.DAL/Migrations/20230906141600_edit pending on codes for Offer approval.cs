using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editpendingoncodesforOfferapproval : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a837042f-aaf1-457e-8643-e92edf41783b"),
                column: "NameAr",
                value: "مدير إدارة الإستقطاب و التقييم");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b8371447-6b5b-4ca5-bc0c-e793dffe4697"),
                column: "NameAr",
                value: "مدير إدارة التوظيف و التأهيل");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a837042f-aaf1-457e-8643-e92edf41783b"),
                column: "NameAr",
                value: "تحديد المصادر وتقييم المدير");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b8371447-6b5b-4ca5-bc0c-e793dffe4697"),
                column: "NameAr",
                value: "مدير التوظيف والإعداد");
        }
    }
}
