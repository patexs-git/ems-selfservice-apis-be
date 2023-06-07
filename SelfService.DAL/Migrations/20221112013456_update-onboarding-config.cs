using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateonboardingconfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "OnboardingChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "OnboardingChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "OnboardingChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OnboardingChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "OnboardingChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "OnboardingChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "OnboardingChecklistConfigurations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "OnboardingChecklistConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "OnboardingChecklistConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "OnboardingChecklistConfigurations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OnboardingChecklistConfigurations",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "OnboardingChecklistConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "OnboardingChecklistConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "OnboardingChecklistConfigurations",
                type: "datetime2",
                nullable: true);
        }
    }
}
