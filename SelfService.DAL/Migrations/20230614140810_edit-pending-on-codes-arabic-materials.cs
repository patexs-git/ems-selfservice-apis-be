using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editpendingoncodesarabicmaterials : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("052bd996-189f-409a-947e-6015c4f0cfbc"),
                column: "NameAr",
                value: "مشرف / حارس امن المرافق - دخول");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("484fde6b-d0d3-4122-b830-6d9d888d9fad"),
                column: "NameAr",
                value: "مشرف / حارس امن المرافق - دخول - خروج");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e07db067-0f3d-40b7-a96b-cdd4d93a2f0f"),
                column: "NameAr",
                value: "مشرف / حارس امن المرافق - خروج");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ecc74439-0581-48bd-83b6-b86ac3bcf3a1"),
                column: "NameAr",
                value: "مدير امن المرافق");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("052bd996-189f-409a-947e-6015c4f0cfbc"),
                column: "NameAr",
                value: "entry Location Executer");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("484fde6b-d0d3-4122-b830-6d9d888d9fad"),
                column: "NameAr",
                value: "entry Exit Pool");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e07db067-0f3d-40b7-a96b-cdd4d93a2f0f"),
                column: "NameAr",
                value: "exit Location Executer");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ecc74439-0581-48bd-83b6-b86ac3bcf3a1"),
                column: "NameAr",
                value: "Security Manager");
        }
    }
}
