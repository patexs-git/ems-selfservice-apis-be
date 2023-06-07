using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class brandContentManagementSectionHeadbrandContentManagementOfficerbrandContentManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0ff9ab29-b9ae-4550-b012-d10c5757ffc5"), "إدارة محتوى العلامة التجارية", "Brand Content Management", "brandContentManagement" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("f07cd37d-b0d2-42a7-9959-5b8859f6c7ec"), "مسؤول إدارة محتوى العلامة التجارية", "Brand Content Management Officer", "brandContentManagementOfficer" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("659aaaff-b53a-4283-b1f9-1f618f502336"), "رئيس قسم إدارة محتوى العلامة التجارية", "Brand Content Management Section Head", "brandContentManagementSectionHead" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0ff9ab29-b9ae-4550-b012-d10c5757ffc5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("659aaaff-b53a-4283-b1f9-1f618f502336"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f07cd37d-b0d2-42a7-9959-5b8859f6c7ec"));
        }
    }
}
