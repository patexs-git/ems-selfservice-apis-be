using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editpendingoncodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("00118d26-9e10-4736-ad1d-e3f0e8e5ddf2"),
                column: "NameAr",
                value: "مدير قسم عمليات المعاينة/البحري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("017d1256-b199-405c-89a9-6af5e9031473"),
                column: "NameAr",
                value: "قسم عمليات المعاينة/البحري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0f367bcd-7568-4efb-9c3e-65589a6c8c98"),
                column: "NameAr",
                value: "قسم القيمة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("14fdbf58-2be2-471f-99d9-6f20068669fb"),
                column: "NameAr",
                value: "مدير قسم عمليات المعاينة/البري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("566cbb2e-f0a7-48ee-aafa-88f5357df597"),
                column: "NameAr",
                value: "مدير قسم القيمة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6e8033b2-94cf-4583-ab95-c1eaa06b5984"),
                column: "NameAr",
                value: "قسم عمليات المعاينة/الجوي");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7d9b0cae-cf43-47e4-8bf9-4c575e2fa0a6"),
                column: "NameAr",
                value: "مدير قسم الغش التجاري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ad69b206-4589-4582-832f-46cf16a2594c"),
                column: "NameAr",
                value: "قسم الغش التجاري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f695def7-2256-4612-b9fe-a32eee00cec2"),
                column: "NameAr",
                value: "مدير قسم عمليات المعاينة/الجوي");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f6ac0d45-9fec-4eba-aaf8-d4423bc6396e"),
                column: "NameAr",
                value: "قسم عمليات المعاينة/البري");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("00118d26-9e10-4736-ad1d-e3f0e8e5ddf2"),
                column: "NameAr",
                value: "مدير قسم عمليات المعاينة/البحرى");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("017d1256-b199-405c-89a9-6af5e9031473"),
                column: "NameAr",
                value: "قسم عمليات المعاينة/البحرى");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0f367bcd-7568-4efb-9c3e-65589a6c8c98"),
                column: "NameAr",
                value: "قسم القيمه");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("14fdbf58-2be2-471f-99d9-6f20068669fb"),
                column: "NameAr",
                value: "مدير قسم عمليات المعاينة/البرى");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("566cbb2e-f0a7-48ee-aafa-88f5357df597"),
                column: "NameAr",
                value: "مدير قسم القيمه");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6e8033b2-94cf-4583-ab95-c1eaa06b5984"),
                column: "NameAr",
                value: "قسم عمليات المعاينة/الجوى");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7d9b0cae-cf43-47e4-8bf9-4c575e2fa0a6"),
                column: "NameAr",
                value: "مدير قسم الغش التجارى");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ad69b206-4589-4582-832f-46cf16a2594c"),
                column: "NameAr",
                value: "قسم الغش التجارى");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f695def7-2256-4612-b9fe-a32eee00cec2"),
                column: "NameAr",
                value: "مدير قسم عمليات المعاينة/الجوى");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f6ac0d45-9fec-4eba-aaf8-d4423bc6396e"),
                column: "NameAr",
                value: "قسم عمليات المعاينة/البرى");
        }
    }
}
