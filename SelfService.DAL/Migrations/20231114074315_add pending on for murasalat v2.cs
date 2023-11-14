using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingonformurasalatv2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("009c5e38-9a26-4513-bc5f-9e65c5ac84ae"), "فريق تنفيذ المرسلات", "MURASALAT Execution Team", "MurasalatV2ExecutionTeam" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("009c5e38-9a26-4513-bc5f-9e65c5ac84ae"));
        }
    }
}
