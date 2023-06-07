using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class IRRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IRRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    BusinessOwnerAR = table.Column<string>(nullable: true),
                    BusinessOwnerEn = table.Column<string>(nullable: true),
                    BusinessUnitAR = table.Column<string>(nullable: true),
                    BusinessUnitEn = table.Column<string>(nullable: true),
                    IRTitleAr = table.Column<string>(nullable: true),
                    IRTitleEN = table.Column<string>(nullable: true),
                    ChangeReasonAr = table.Column<string>(nullable: true),
                    ChangeReasonEn = table.Column<string>(nullable: true),
                    CurrentSituationAr = table.Column<string>(nullable: true),
                    CurrentSituationEn = table.Column<string>(nullable: true),
                    ProposedSolutionAr = table.Column<string>(nullable: true),
                    ProposedSolutionEn = table.Column<string>(nullable: true),
                    ChangeLevelAr = table.Column<string>(nullable: true),
                    ChangeLevelEn = table.Column<string>(nullable: true),
                    ImpactedApplicationAr = table.Column<string>(nullable: true),
                    ImpactedApplicationEn = table.Column<string>(nullable: true),
                    ImpactedDepartmentAr = table.Column<string>(nullable: true),
                    ImpactedDepartmentEn = table.Column<string>(nullable: true),
                    ImpactedProcessAr = table.Column<string>(nullable: true),
                    ImpactedProcessEn = table.Column<string>(nullable: true),
                    OperationalExcellenceAr = table.Column<string>(nullable: true),
                    OperationalExcellenceEn = table.Column<string>(nullable: true),
                    ChangeTypeAr = table.Column<string>(nullable: true),
                    ChangeTypeEn = table.Column<string>(nullable: true),
                    ChangeSubTypeAr = table.Column<string>(nullable: true),
                    ChangeSubTypeEn = table.Column<string>(nullable: true),
                    levelOfRiskAr = table.Column<string>(nullable: true),
                    levelOfRiskEn = table.Column<string>(nullable: true),
                    PriorityAr = table.Column<string>(nullable: true),
                    PriorityEn = table.Column<string>(nullable: true),
                    PriorityJustificationAr = table.Column<string>(nullable: true),
                    PriorityJustificationEn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IRRequests", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IRRequests");
        }
    }
}
