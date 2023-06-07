using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveUnusedPropertiesInRequestActivity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "RequestActivities");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "RequestActivities");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "RequestActivities");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "RequestActivities");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "RequestActivities");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "RequestActivities");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "RequestActivities");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "RequestActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "RequestActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "RequestActivities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "RequestActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "RequestActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "RequestActivities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "RequestActivities",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
