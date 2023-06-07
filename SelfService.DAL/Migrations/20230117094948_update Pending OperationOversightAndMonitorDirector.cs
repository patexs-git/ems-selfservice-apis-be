using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatePendingOperationOversightAndMonitorDirector : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0d9d145e-1be7-4a33-b087-4996bd6f1f41"),
                column: "NameAr",
                value: "مدير إدارة مراقبة العمليات");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("17452894-ff76-4826-9efd-d3856f33ac43"),
                column: "NameAr",
                value: "وكيل المحافظ للتواصل المؤسسي والتوعية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4cfd0edb-8804-411a-84d0-35f563c2271c"),
                column: "NameAr",
                value: "مدير قسم الرقابة التشغيلية");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0d9d145e-1be7-4a33-b087-4996bd6f1f41"),
                column: "NameAr",
                value: "مدير الإشراف على العمليات ومراقبة العمليات");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("17452894-ff76-4826-9efd-d3856f33ac43"),
                column: "NameAr",
                value: "نائب المحافظ للإتصالات والتوعية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4cfd0edb-8804-411a-84d0-35f563c2271c"),
                column: "NameAr",
                value: "رئيس قسم الإشراف على العمليات ومراقبة العمليات");
        }
    }
}
