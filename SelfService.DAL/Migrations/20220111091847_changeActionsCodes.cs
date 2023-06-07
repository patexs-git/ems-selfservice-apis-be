using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class changeActionsCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                column: "ActionCode",
                value: "REJECTED_STARTING_WORK");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"),
                column: "ActionCode",
                value: "APPROVED_STARTING_WORK");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                column: "ActionCode",
                value: "RejectedStartingWork");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"),
                column: "ActionCode",
                value: "ApprovedStartingWork");
        }
    }
}
