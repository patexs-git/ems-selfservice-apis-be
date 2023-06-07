using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class changeLableName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("7c352cb9-ebce-428a-b0a4-fb4490063f74"),
                column: "LabelEn",
                value: "Completed");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("7c352cb9-ebce-428a-b0a4-fb4490063f74"),
                column: "LabelEn",
                value: "Confirm Readiness");
        }
    }
}
