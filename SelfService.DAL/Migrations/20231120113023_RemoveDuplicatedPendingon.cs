using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveDuplicatedPendingon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e3eb881e-2ad6-446d-bdb1-fbb4ed8bf973"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("e3eb881e-2ad6-446d-bdb1-fbb4ed8bf973"), "فريق التنفيذ NEBRAS", "NEBRAS ExecutionTeam", "NEBRASExecutionTeam" });
        }
    }
}
