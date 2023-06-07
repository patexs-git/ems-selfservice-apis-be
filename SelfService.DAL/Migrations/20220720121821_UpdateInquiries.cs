using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateInquiries : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("264f5a36-6104-4525-8889-e919a15c8cf2"),
                column: "NameAr",
                value: "استفسار نهاية الخدمة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4e6b1b3b-9904-4642-95e4-c93dab167ab5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { " استفسار الشهادات و الخطابات", "Certificates and Letters" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("264f5a36-6104-4525-8889-e919a15c8cf2"),
                column: "NameAr",
                value: "استفسار نهايه الخدمه");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4e6b1b3b-9904-4642-95e4-c93dab167ab5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "Certificates and Letters", "استفسار الشهادات و الخطابات" });
        }
    }
}
