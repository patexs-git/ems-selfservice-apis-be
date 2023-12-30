using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class brandandcontentserviceedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("bfe8a48b-d652-4738-a902-0b539f8312ad"),
                column: "StyleCode",
                value: "GREEN");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("bfe8a48b-d652-4738-a902-0b539f8312ad"),
                column: "StyleCode",
                value: "ORANGE");
        }
    }
}
