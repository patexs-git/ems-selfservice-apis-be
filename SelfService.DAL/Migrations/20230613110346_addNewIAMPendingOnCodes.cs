using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNewIAMPendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("515b7ea6-6ced-458f-8dde-259922311c26"), "إدارة الهوية والوصول", "Access Management Team", "AccessManagementIAM" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("129ebfa2-0ec0-4302-9c4c-77c381b27dca"), "إدارة الحوكمة والامتثال", "Governance and Compliance Management", "GovernanceComplianceIAM" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("129ebfa2-0ec0-4302-9c4c-77c381b27dca"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("515b7ea6-6ced-458f-8dde-259922311c26"));
        }
    }
}
