using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSScoreCriteriaConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSScoreCriteriaConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Score = table.Column<decimal>(nullable: false),
                    EMSScoreCriteriaConfigDetail = table.Column<string>(nullable: true),
                    SheetId = table.Column<Guid>(nullable: true),
                    SheetUrl = table.Column<string>(nullable: true),
                    SheetName = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSScoreCriteriaConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EMSScoreCriteriaEmployeeConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EmployeeCode = table.Column<string>(nullable: true),
                    ValidDate = table.Column<DateTime>(nullable: false),
                    EMSScoreCriteriaConfigurationId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSScoreCriteriaEmployeeConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSScoreCriteriaEmployeeConfigurations_EMSScoreCriteriaConfigurations_EMSScoreCriteriaConfigurationId",
                        column: x => x.EMSScoreCriteriaConfigurationId,
                        principalTable: "EMSScoreCriteriaConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EMSScoreCriteriaEmployeeConfigurations_EMSScoreCriteriaConfigurationId",
                table: "EMSScoreCriteriaEmployeeConfigurations",
                column: "EMSScoreCriteriaConfigurationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSScoreCriteriaEmployeeConfigurations");

            migrationBuilder.DropTable(
                name: "EMSScoreCriteriaConfigurations");
        }
    }
}
