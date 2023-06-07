using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSLAFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Action",
                table: "Tasks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Tasks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EscalationDueDate",
                table: "Tasks",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EscalationNumberOfDays",
                table: "Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EscelationAction",
                table: "Tasks",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfDays",
                table: "Tasks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Action",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "EscalationDueDate",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "EscalationNumberOfDays",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "EscelationAction",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "NumberOfDays",
                table: "Tasks");
        }
    }
}
