using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateRequestStatusHold : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("283a68ea-5bbc-4c25-89d6-f6ccec96a463"),
                column: "StyleCode",
                value: "BLUE2");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("680d06b1-adff-4b2e-ad8f-3eea458ef294"),
                column: "StyleCode",
                value: "BLUE2");

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 16,
                column: "NameEn",
                value: "On Hold");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("283a68ea-5bbc-4c25-89d6-f6ccec96a463"),
                column: "StyleCode",
                value: "GREEN2");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("680d06b1-adff-4b2e-ad8f-3eea458ef294"),
                column: "StyleCode",
                value: "GREEN2");

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 16,
                column: "NameEn",
                value: "Hold");
        }
    }
}
