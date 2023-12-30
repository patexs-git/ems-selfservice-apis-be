using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class renamependingonforbrandcontentservice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7c5a2ef2-34a4-4bef-a5d7-5e49c20f73d3"),
                column: "NameAr",
                value: "مدير مقدم الطلب");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eeee664e-2727-4f69-b177-9728c9bdb927"),
                column: "NameAr",
                value: "مدير مقدم الطلب");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7c5a2ef2-34a4-4bef-a5d7-5e49c20f73d3"),
                column: "NameAr",
                value: "Requester Director");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eeee664e-2727-4f69-b177-9728c9bdb927"),
                column: "NameAr",
                value: "Requester Director");
        }
    }
}
