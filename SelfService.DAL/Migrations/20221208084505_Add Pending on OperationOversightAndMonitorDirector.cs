using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingonOperationOversightAndMonitorDirector : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d43b1d3-8504-49d8-8077-0bc2555d6b22"),
                column: "NameEn",
                value: "Networks Director");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("80735b47-7fba-4719-a5e0-deda693829ad"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير إدارة مراقبة العمليات", "Operational Oversight Director" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0d9d145e-1be7-4a33-b087-4996bd6f1f41"), "مدير الإشراف على العمليات ومراقبة العمليات", "Operational Oversight & Operations Monitoring Director", "OperationOversightAndMonitorDirector" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0d9d145e-1be7-4a33-b087-4996bd6f1f41"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d43b1d3-8504-49d8-8077-0bc2555d6b22"),
                column: "NameEn",
                value: "Infrastructure Asset Management Officers");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("80735b47-7fba-4719-a5e0-deda693829ad"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير الإشراف على العمليات ومراقبة العمليات", "Operational Oversight & Operations Monitoring Director" });
        }
    }
}
