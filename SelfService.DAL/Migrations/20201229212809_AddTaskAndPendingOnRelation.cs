using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddTaskAndPendingOnRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_RequestPendingOns_RequestPendingOnId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_RequestPendingOnId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "RequestPendingOnId",
                table: "Tasks");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TaskPendingOnId",
                table: "Tasks",
                column: "TaskPendingOnId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_RequestPendingOns_TaskPendingOnId",
                table: "Tasks",
                column: "TaskPendingOnId",
                principalTable: "RequestPendingOns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_RequestPendingOns_TaskPendingOnId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_TaskPendingOnId",
                table: "Tasks");

            migrationBuilder.AddColumn<Guid>(
                name: "RequestPendingOnId",
                table: "Tasks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_RequestPendingOnId",
                table: "Tasks",
                column: "RequestPendingOnId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_RequestPendingOns_RequestPendingOnId",
                table: "Tasks",
                column: "RequestPendingOnId",
                principalTable: "RequestPendingOns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
