using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveUnUsedPropertiesInAction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Actions");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "Actions");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Actions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Actions");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "Actions");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "Actions");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Actions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Actions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "Actions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Actions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Actions",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "Actions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "Actions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Actions",
                type: "datetime2",
                nullable: true);
        }
    }
}
