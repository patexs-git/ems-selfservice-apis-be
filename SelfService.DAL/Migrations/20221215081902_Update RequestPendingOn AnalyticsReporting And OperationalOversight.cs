using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateRequestPendingOnAnalyticsReportingAndOperationalOversight : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("08ca1a01-b930-475d-89e8-b86adce0ba81"),
                column: "NameEn",
                value: "Pool of Analytics & Reporting");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9bc8844d-5a09-41a1-8629-b7fcf453a885"),
                column: "NameEn",
                value: "Pool of Operational Oversight");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("08ca1a01-b930-475d-89e8-b86adce0ba81"),
                column: "NameEn",
                value: "Analytics and Reporting");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9bc8844d-5a09-41a1-8629-b7fcf453a885"),
                column: "NameEn",
                value: "Operational Oversight");
        }
    }
}
