using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatespecialscoringconfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "SpecialCaseScoringConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "SpecialCaseScoringConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "SpecialCaseScoringConfigurations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "SpecialCaseScoringConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "SpecialCaseScoringConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "SpecialCaseScoringConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "SpecialCaseScoringConfigurations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "SpecialCaseScoringConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "SpecialCaseScoringConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "SpecialCaseScoringConfigurations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "SpecialCaseScoringConfigurations",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "SpecialCaseScoringConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "SpecialCaseScoringConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "SpecialCaseScoringConfigurations",
                type: "datetime2",
                nullable: true);
        }
    }
}
