using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class fixInfrastructureTeamlocalization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c268898b-17a9-4265-9ae8-ee1ffa205a24"),
                column: "NameAr",
                value: "فريق البنية التحتية");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c268898b-17a9-4265-9ae8-ee1ffa205a24"),
                column: "NameAr",
                value: "Infrastructure Team");
        }
    }
}
