using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddingCreatedDateToSpecialCircuConfigurationEntities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "SpecialCircuTransferRequest",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "SpecialCaseScoringConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "OnboardingChecklistConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ITReceiveRequestConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "HandoverChecklistConfigurations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "SpecialCircuTransferRequest");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "SpecialCaseScoringConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "OnboardingChecklistConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ITReceiveRequestConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "HandoverChecklistConfigurations");
        }
    }
}
