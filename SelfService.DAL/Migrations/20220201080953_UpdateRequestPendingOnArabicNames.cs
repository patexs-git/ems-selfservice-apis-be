using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateRequestPendingOnArabicNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("267cf90b-d2fc-4e9a-88e4-d3005ef9f626"),
                column: "NameAr",
                value: "مدير المنفذ");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48996643-1d33-4849-8501-f2ac63d8eca0"),
                column: "NameAr",
                value: "مدير ادارة تصميم وتخطيط القوى العاملة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("52bd7a9c-d058-4d97-ab76-85ef55cf7ca1"),
                column: "NameAr",
                value: "وكيل راس المال البشري");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("267cf90b-d2fc-4e9a-88e4-d3005ef9f626"),
                column: "NameAr",
                value: "مدير الميناء");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48996643-1d33-4849-8501-f2ac63d8eca0"),
                column: "NameAr",
                value: "مدير القوى العاملة والتصميم والتخطيط");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("52bd7a9c-d058-4d97-ab76-85ef55cf7ca1"),
                column: "NameAr",
                value: "نائب رأس المال البشري");
        }
    }
}
