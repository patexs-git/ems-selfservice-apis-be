using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatehandoverconfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "HandoverChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "HandoverChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "HandoverChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "HandoverChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "HandoverChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "HandoverChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "HandoverChecklistConfigurations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "HandoverChecklistConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "HandoverChecklistConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "HandoverChecklistConfigurations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "HandoverChecklistConfigurations",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "HandoverChecklistConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "HandoverChecklistConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "HandoverChecklistConfigurations",
                type: "datetime2",
                nullable: true);
        }
    }
}
