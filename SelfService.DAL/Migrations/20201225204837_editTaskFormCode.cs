using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editTaskFormCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tasks_TaskFormId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "TaskFormId",
                table: "Tasks");

            migrationBuilder.AddColumn<string>(
                name: "TaskFormCode",
                table: "Tasks",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TaskFormCode",
                table: "Tasks",
                column: "TaskFormCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tasks_TaskFormCode",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "TaskFormCode",
                table: "Tasks");

            migrationBuilder.AddColumn<Guid>(
                name: "TaskFormId",
                table: "Tasks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TaskFormId",
                table: "Tasks",
                column: "TaskFormId");
        }
    }
}
