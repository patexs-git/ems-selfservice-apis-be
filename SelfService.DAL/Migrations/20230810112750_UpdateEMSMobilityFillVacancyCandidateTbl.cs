using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateEMSMobilityFillVacancyCandidateTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSMobilityFillVacancyCandidates",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<string>(nullable: true),
                    EmployeeNameAr = table.Column<string>(nullable: true),
                    EmployeeNameEn = table.Column<string>(nullable: true),
                    JobCode = table.Column<string>(nullable: true),
                    JobTitleEN = table.Column<string>(nullable: true),
                    JobTitleAR = table.Column<string>(nullable: true),
                    LocationCode = table.Column<string>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    SectorCode = table.Column<string>(nullable: true),
                    SectorEN = table.Column<string>(nullable: true),
                    SectorAR = table.Column<string>(nullable: true),
                    GeneralDepartmentCode = table.Column<string>(nullable: true),
                    GeneralDepartmentEN = table.Column<string>(nullable: true),
                    GeneralDepartmentAR = table.Column<string>(nullable: true),
                    DepartmentCode = table.Column<string>(nullable: true),
                    DepartmentEN = table.Column<string>(nullable: true),
                    DepartmentAR = table.Column<string>(nullable: true),
                    DevisionCode = table.Column<string>(nullable: true),
                    DevisionEN = table.Column<string>(nullable: true),
                    DevisionAR = table.Column<string>(nullable: true),
                    SectionCode = table.Column<string>(nullable: true),
                    SectionEN = table.Column<string>(nullable: true),
                    SectionAR = table.Column<string>(nullable: true),
                    UnitCode = table.Column<string>(nullable: true),
                    UnitEN = table.Column<string>(nullable: true),
                    UnitAR = table.Column<string>(nullable: true),
                    Qualification = table.Column<string>(nullable: true),
                    BirthDate = table.Column<string>(nullable: true),
                    HiringDate = table.Column<DateTime>(nullable: false),
                    TopRanked = table.Column<bool>(nullable: true),
                    IsSelected = table.Column<bool>(nullable: true),
                    UnSelectReason = table.Column<string>(nullable: true),
                    Score = table.Column<decimal>(nullable: false),
                    MobilityIndex = table.Column<decimal>(nullable: false),
                    SpecialCaseScore = table.Column<decimal>(nullable: false),
                    TotaleScore = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSMobilityFillVacancyCandidates", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSMobilityFillVacancyCandidates");
        }
    }
}
