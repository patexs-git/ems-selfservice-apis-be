using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addPendingCodesForPRocessDocumenations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("3216344c-90b1-4081-98d4-4249a95414c9"), "إدارة التميز المؤسسي", "Organizational Excellence", "OrganizationalExellance" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6a787c7b-b649-4ff5-9249-0ed24f6a3e48"), "فريق التنفيذ", "Execution Team", "ExecutionTeamPDR" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3216344c-90b1-4081-98d4-4249a95414c9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6a787c7b-b649-4ff5-9249-0ed24f6a3e48"));
        }
    }
}
