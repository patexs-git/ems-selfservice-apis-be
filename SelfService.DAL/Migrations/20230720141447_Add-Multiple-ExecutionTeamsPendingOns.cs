using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddMultipleExecutionTeamsPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("1ae9ae22-177c-403a-97a1-105f3e0837de"), "فريق التنفيذ بديوان", "Diwan Execution Team", "DIWANExecutionTeam" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("fb4612b1-db34-4128-97df-db5ad636622e"), "فريق التنفيذ في SAP ERP", "SAP ERP Execution Team", "SAPERPExecutionTeam" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("27ac5b08-cce2-4967-aa10-ca1d6ed319fb"), "فريق التنفيذ بسهل", "SAHL Execution Team", "SAHLExecutionTeam" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1ae9ae22-177c-403a-97a1-105f3e0837de"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("27ac5b08-cce2-4967-aa10-ca1d6ed319fb"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fb4612b1-db34-4128-97df-db5ad636622e"));
        }
    }
}
