using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addPendingCodesForProcessDoc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("a7c96d36-9d2c-4065-b9d6-f8c96a078d4d"), "إدارة التميز المؤسسي", "Organizational Excellence", "OrganizationalExellancePolicy" },
                    { new Guid("7c69da03-a47c-4553-922d-445350427e67"), "إدارة التميز المؤسسي", "Organizational Excellence", "OrganizationalExellanceSLA" },
                    { new Guid("d2c15cfc-8ef1-4d1b-bea6-bfc18007e95c"), "إدارة التميز المؤسسي", "Organizational Excellence", "OrganizationalExellanceCertificate" },
                    { new Guid("8fcb8b77-d80d-443c-92b2-67779827387c"), "فريق التنفيذ", "Execution Team", "ExecutionTeamPolicy" },
                    { new Guid("f14a28e1-9c45-43b8-a34e-4cc1b49c549a"), "فريق التنفيذ", "Execution Team", "ExecutionTeamSLA" },
                    { new Guid("da8a8e5b-66eb-4d18-8a91-07617adc8a64"), "فريق التنفيذ", "Execution Team", "ExecutionTeamCertificate" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7c69da03-a47c-4553-922d-445350427e67"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8fcb8b77-d80d-443c-92b2-67779827387c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a7c96d36-9d2c-4065-b9d6-f8c96a078d4d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d2c15cfc-8ef1-4d1b-bea6-bfc18007e95c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("da8a8e5b-66eb-4d18-8a91-07617adc8a64"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f14a28e1-9c45-43b8-a34e-4cc1b49c549a"));
        }
    }
}
