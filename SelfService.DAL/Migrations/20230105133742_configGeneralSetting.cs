using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class configGeneralSetting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeneralSettingsConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    JobVacanciesInCurrnetDept = table.Column<int>(nullable: false),
                    AllowedNumOfJobApplication = table.Column<int>(nullable: false),
                    NumOfActiveApplicationAtTime = table.Column<int>(nullable: false),
                    MinNumOfCandidates = table.Column<int>(nullable: false),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralSettingsConfigurations", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GeneralSettingsConfigurations");
        }
    }
}
