using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSFillVacancy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSMobilityFillVacancies",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    StatusId = table.Column<int>(nullable: true),
                    VacancyCode = table.Column<string>(nullable: true),
                    VacancyGrade = table.Column<string>(nullable: true),
                    VacancyJobTitleCode = table.Column<string>(nullable: true),
                    VacancyJobTitleEN = table.Column<string>(nullable: true),
                    VacancyJobTitleAR = table.Column<string>(nullable: true),
                    RequestPendingOnId = table.Column<Guid>(nullable: true),
                    RequestDate = table.Column<DateTime>(nullable: false),
                    RequesterName = table.Column<string>(nullable: true),
                    SectorCode = table.Column<string>(nullable: true),
                    SectorEN = table.Column<string>(nullable: true),
                    SectorAR = table.Column<string>(nullable: true),
                    LocationCode = table.Column<string>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    HasFinancialImpact = table.Column<bool>(nullable: true),
                    FutureManagerId = table.Column<string>(nullable: true),
                    FutureManagerName = table.Column<string>(nullable: true),
                    EffectiveDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSMobilityFillVacancies", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSMobilityFillVacancies");
        }
    }
}
