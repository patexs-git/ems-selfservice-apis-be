using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddEMSRotationPlanPreparationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSRotationPlanPreparations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    EMSRotationPlanPreparationDetails = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    EMSMobilityEngineConfigurationId = table.Column<Guid>(nullable: true),
                    EMSMobilityIndexConfigurationId = table.Column<Guid>(nullable: true),
                    EMSGeneralConfigurationId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSRotationPlanPreparations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSRotationPlanPreparations_EMSGeneralConfigurations_EMSGeneralConfigurationId",
                        column: x => x.EMSGeneralConfigurationId,
                        principalTable: "EMSGeneralConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EMSRotationPlanPreparations_EMSMobilityEngineConfigurations_EMSMobilityEngineConfigurationId",
                        column: x => x.EMSMobilityEngineConfigurationId,
                        principalTable: "EMSMobilityEngineConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EMSRotationPlanPreparations_EMSMobilityIndexConfigurations_EMSMobilityIndexConfigurationId",
                        column: x => x.EMSMobilityIndexConfigurationId,
                        principalTable: "EMSMobilityIndexConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationPlanPreparations_EMSGeneralConfigurationId",
                table: "EMSRotationPlanPreparations",
                column: "EMSGeneralConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationPlanPreparations_EMSMobilityEngineConfigurationId",
                table: "EMSRotationPlanPreparations",
                column: "EMSMobilityEngineConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationPlanPreparations_EMSMobilityIndexConfigurationId",
                table: "EMSRotationPlanPreparations",
                column: "EMSMobilityIndexConfigurationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSRotationPlanPreparations");
        }
    }
}
