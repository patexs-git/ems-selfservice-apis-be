using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateProtocolEventmngemntSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2adb9594-4ef5-4a61-848f-01e78824039a"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الإدارة العامة للفعاليات والمراسم التنفيذية", "General Department of Events & Executive Protocol" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2adb9594-4ef5-4a61-848f-01e78824039a"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إدارة الحدث والبروتوكول", "Protocol and event management Pool" });
        }
    }
}
