using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPendingOnCodeSecurityAffairsAgency : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6d85276d-c83e-4fbe-b8e1-22fa4c7cd6c6"), "وكالة الشؤون الأمنية", "Security Affairs Agency", "SecurityAffairsAgency" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d85276d-c83e-4fbe-b8e1-22fa4c7cd6c6"));
        }
    }
}
