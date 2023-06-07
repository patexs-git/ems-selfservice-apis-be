using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class fixactioncolor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("cf5cfb3d-7d00-4853-86bd-0741c38f4b45"),
                column: "StyleCode",
                value: "ORANGE");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("cf5cfb3d-7d00-4853-86bd-0741c38f4b45"),
                column: "StyleCode",
                value: "GREEN");
        }
    }
}
