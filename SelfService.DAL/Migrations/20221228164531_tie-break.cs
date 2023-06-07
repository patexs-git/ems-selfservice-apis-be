using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class tiebreak : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TieBreakCriteriaConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TieBreakCriteriaConfigDetail = table.Column<string>(nullable: true),
                    TotalPercentageYearOfExperienceInZatca = table.Column<int>(nullable: false),
                    TotalPercentageOfLevelEducation = table.Column<int>(nullable: false),
                    AveragePercentagePerformanceLastTwoYear = table.Column<int>(nullable: false),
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
                    table.PrimaryKey("PK_TieBreakCriteriaConfigurations", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TieBreakCriteriaConfigurations");
        }
    }
}
