using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddingNewAccessManagementPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("3660c609-ccbf-4059-8228-89479ab69c80"), "فريق الأمن السيبرانى", "Cyber Security", "CyberSecuritySAC" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0ead4052-6248-48fa-be81-dd3e6ec0ca78"), "فريق إدارة الوصول", "Access Management", "AccessManagementSAC" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("dd770114-338d-4b19-9f6b-90f96ae24360"), "فريق التنفيذ", "Execution Team", "ExecutionTeamSAC" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0ead4052-6248-48fa-be81-dd3e6ec0ca78"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3660c609-ccbf-4059-8228-89479ab69c80"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd770114-338d-4b19-9f6b-90f96ae24360"));
        }
    }
}
