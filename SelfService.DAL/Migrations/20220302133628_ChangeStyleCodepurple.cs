using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeStyleCodepurple : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("284e67a2-49ac-4f83-b46b-2cbab93fb34f"),
                column: "StyleCode",
                value: "purple");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("284e67a2-49ac-4f83-b46b-2cbab93fb34f"),
                column: "StyleCode",
                value: "#c7bfe2");
        }
    }
}
