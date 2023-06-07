using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addadminaccesspendingons : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("22b5cf60-8254-4b08-a6ba-7fe3857d6b01"), "قسم دعم التطبيقات", "Application Support Department", "ApplicationSupportDept" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("8ab61986-e031-4eb5-84db-242125e30e4a"), "صلاحيات نظام ساب", "SAP Authorization", "SAPAuthorization" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("22b5cf60-8254-4b08-a6ba-7fe3857d6b01"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8ab61986-e031-4eb5-84db-242125e30e4a"));
        }
    }
}
