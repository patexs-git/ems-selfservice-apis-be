using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class PramConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ParamAppliedDuringSmartMatchJobConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    JobFamily = table.Column<bool>(nullable: false),
                    YearsOfExperience = table.Column<bool>(nullable: false),
                    Education = table.Column<bool>(nullable: false),
                    Competency = table.Column<bool>(nullable: false),
                    CompetencyMatchPercentage = table.Column<int>(nullable: false),
                    NumOfCompetencyForMatching = table.Column<int>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParamAppliedDuringSmartMatchJobConfigurations", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ParamAppliedDuringSmartMatchJobConfigurations");
        }
    }
}
