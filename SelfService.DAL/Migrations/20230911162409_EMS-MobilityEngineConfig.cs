using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSMobilityEngineConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSMobilityEngineViolations_EMSMobilityEngineConfigurations_MobilityEngineConfigurationId",
                table: "EMSMobilityEngineViolations");

            migrationBuilder.DropIndex(
                name: "IX_EMSMobilityEngineViolations_MobilityEngineConfigurationId",
                table: "EMSMobilityEngineViolations");

            migrationBuilder.DropColumn(
                name: "MobilityEngineConfigurationId",
                table: "EMSMobilityEngineViolations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MobilityEngineConfigurationId",
                table: "EMSMobilityEngineViolations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EMSMobilityEngineViolations_MobilityEngineConfigurationId",
                table: "EMSMobilityEngineViolations",
                column: "MobilityEngineConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_EMSMobilityEngineViolations_EMSMobilityEngineConfigurations_MobilityEngineConfigurationId",
                table: "EMSMobilityEngineViolations",
                column: "MobilityEngineConfigurationId",
                principalTable: "EMSMobilityEngineConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
