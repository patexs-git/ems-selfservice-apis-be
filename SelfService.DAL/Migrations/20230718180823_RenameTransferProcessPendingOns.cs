using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RenameTransferProcessPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("02bc4e52-6448-4a03-9e11-4a201d604750"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "نائب/ وكيل المحافظ للقطاع المنتقل إليه", "Vice/Deputy Governor of Future Sector" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("03248026-8edd-4794-ab07-b9929be63c0a"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "نائب/ وكيل المحافظ للقطاع الحالي", "Vice/Deputy Governor of Current Sector" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("44c46ad7-3279-4e2f-8199-d14ffd9c0439"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { " المدير المباشر المستقبلي", "Future Line Manager" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("68d4fc1a-8c61-4b60-b4e4-765dbb534317"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { " المدير المباشر الحالي", "Current Line Manager" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ce2f82e8-1f1f-4c07-9174-6ba95f620057"),
                column: "NameAr",
                value: "مدير إدارة التطوير التنظيمي وتخطيط القوى العاملة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d7aebd7d-c0b7-4ed0-b123-e52f624306b0"),
                column: "NameAr",
                value: "مدير إدارة شركاء أعمال الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("de838741-44d9-44bd-aa39-80e6c2e681cb"),
                column: "NameAr",
                value: "فريق التطوير التنظيمي وتخطيط القوى العاملة");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("02bc4e52-6448-4a03-9e11-4a201d604750"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "وكيل المحافظ للقطاع الجديد", "Deputy Governor of New Sector" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("03248026-8edd-4794-ab07-b9929be63c0a"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "وكيل المحافظ للقطاع الحالي", "Deputy Governor of Current Sector" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("44c46ad7-3279-4e2f-8199-d14ffd9c0439"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { " المدير الجديد - مدير عام الإدارة الجديدة", "Future Manager - GM Future BU" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("68d4fc1a-8c61-4b60-b4e4-765dbb534317"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { " المدير الحالي", "Current Manager" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ce2f82e8-1f1f-4c07-9174-6ba95f620057"),
                column: "NameAr",
                value: "مدير ادارة تخطيط القوى العاملة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d7aebd7d-c0b7-4ed0-b123-e52f624306b0"),
                column: "NameAr",
                value: "مدير إدارة شركاء الأعمال");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("de838741-44d9-44bd-aa39-80e6c2e681cb"),
                column: "NameAr",
                value: "فريق تخطيط القوى العاملة");
        }
    }
}
