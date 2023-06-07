using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateInquiriesPendingOnsName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1b1c2420-a432-499c-94bc-85555cf2cc36"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "استفسار برنامج الادخار", "HR Call Center" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("264f5a36-6104-4525-8889-e919a15c8cf2"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "استغسار نهايه الخدمه", "End of Service" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3a3d8265-9b9c-4bf9-bdf2-1939c1867c54"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "استفسار الإجراءات الحكومية", "Expatriate Services" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ce0fac9-c22a-488a-82e1-c29db5ab68e3"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "استفسار تحول رأس المال البشري", "Transfer Employees" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8f728474-f68d-4042-b5f9-c0dbbd247d19"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "استفسار نظام إدارة الأداء", "Performance Appraisal Inquiry" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e79cf852-5d76-4e8e-a81e-af5245fb903f"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "استفسار دعم التمويل السكني", "Sakani Support" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1b1c2420-a432-499c-94bc-85555cf2cc36"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "HR Call Center", "استفسار برنامج الادخار" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("264f5a36-6104-4525-8889-e919a15c8cf2"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "End of Service", "استغسار نهايه الخدمه" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3a3d8265-9b9c-4bf9-bdf2-1939c1867c54"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "Expatriate Services", "استفسار الإجراءات الحكومية" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ce0fac9-c22a-488a-82e1-c29db5ab68e3"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "Transfer Employees", "استفسار تحول رأس المال البشري" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8f728474-f68d-4042-b5f9-c0dbbd247d19"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "Performance Appraisal Inquiry", "استفسار نظام إدارة الأداء" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e79cf852-5d76-4e8e-a81e-af5245fb903f"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "Sakani Support", "استفسار دعم التمويل السكني" });
        }
    }
}
