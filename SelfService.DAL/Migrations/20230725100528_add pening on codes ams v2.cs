using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpeningoncodesamsv2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("02ddc0ed-5cb9-4fbc-a482-4687bfd79bdf"), "فريق دعم ساب", "SAP Admin Support", "SAPAdminSupport" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("56b86b02-cab6-412b-8579-88ac003eaab5"), "ضريبة القيمة المضافة - الحالة والامتثال", "VAT - Case And Compliance", "VATCaseAndCompliance" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("ea094b94-d446-41fd-84ba-b4c9512103d1"), "الزكاة - الدعوى والامتثال", "Zakah - Case And Compliance", "ZakahCaseAndCompliance" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("02ddc0ed-5cb9-4fbc-a482-4687bfd79bdf"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("56b86b02-cab6-412b-8579-88ac003eaab5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ea094b94-d446-41fd-84ba-b4c9512103d1"));
        }
    }
}
