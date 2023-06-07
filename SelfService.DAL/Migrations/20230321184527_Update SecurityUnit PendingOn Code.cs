using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateSecurityUnitPendingOnCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"),
                column: "PendingOnCode",
                value: "SecurityUnit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"),
                column: "PendingOnCode",
                value: "SecurityOperations");
        }
    }
}
