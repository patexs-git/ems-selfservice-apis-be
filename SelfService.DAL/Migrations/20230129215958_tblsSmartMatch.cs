using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class tblsSmartMatch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GeneralSettingsConfigurationsId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GeneralSettingsConfigurationsId1",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InterviewAssessmentWeightageConfigurationsId1",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InterviewEvaluationTemplateConfigurationsId1",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId1",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SLARequirementsConfigurationsId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SLARequirementsConfigurationsId1",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScoringEngineConfigurationsId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ScoringEngineConfigurationsId1",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SmartJobMatchingNotificationsConfigurationsId1",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TieBreakCriteriaConfigurationsId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TieBreakCriteriaConfigurationsId1",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmployeeProfile",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EmployeeId = table.Column<string>(nullable: true),
                    EmployeeEmail = table.Column<string>(nullable: true),
                    EmployeeNameAr = table.Column<string>(nullable: true),
                    EmployeeNameEn = table.Column<string>(nullable: true),
                    HiringDate = table.Column<DateTime>(nullable: false),
                    Competency = table.Column<string>(nullable: true),
                    JobfamilyId = table.Column<int>(nullable: true),
                    JobfamilyEN = table.Column<string>(nullable: true),
                    JobfamilyAR = table.Column<string>(nullable: true),
                    Yearsofexperience = table.Column<int>(nullable: false),
                    EducationLevelId = table.Column<int>(nullable: false),
                    EducationNameAR = table.Column<string>(nullable: true),
                    EducationNameEN = table.Column<string>(nullable: true),
                    SectorId = table.Column<int>(nullable: true),
                    SectorEN = table.Column<string>(nullable: true),
                    SectorAR = table.Column<string>(nullable: true),
                    GeneralDepartmentId = table.Column<int>(nullable: true),
                    GeneralDepartmentEN = table.Column<string>(nullable: true),
                    GeneralDepartmentAR = table.Column<string>(nullable: true),
                    DepartmentId = table.Column<int>(nullable: true),
                    DepartmentEN = table.Column<string>(nullable: true),
                    DepartmentAR = table.Column<string>(nullable: true),
                    DevisionId = table.Column<int>(nullable: true),
                    DevisionIdEN = table.Column<string>(nullable: true),
                    DevisionIdAR = table.Column<string>(nullable: true),
                    SectionId = table.Column<int>(nullable: true),
                    SectionEN = table.Column<string>(nullable: true),
                    SectionAR = table.Column<string>(nullable: true),
                    UnitId = table.Column<int>(nullable: true),
                    UnitEN = table.Column<string>(nullable: true),
                    UnitAR = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeProfile", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeesJobVacancies",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EmployeeId = table.Column<string>(nullable: true),
                    JobVacancyId = table.Column<string>(nullable: true),
                    IsMatching = table.Column<bool>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true),
                    JobVacancyId1 = table.Column<Guid>(nullable: true),
                    EmployeeId1 = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeesJobVacancies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeesJobVacancies_EmployeeProfile_EmployeeId1",
                        column: x => x.EmployeeId1,
                        principalTable: "EmployeeProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeesJobVacancies_JobVacancy_JobVacancyId1",
                        column: x => x.JobVacancyId1,
                        principalTable: "JobVacancy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 13, 59, 57, 280, DateTimeKind.Local).AddTicks(8784));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 13, 59, 57, 280, DateTimeKind.Local).AddTicks(4410));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 13, 59, 57, 281, DateTimeKind.Local).AddTicks(3186));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 13, 59, 57, 281, DateTimeKind.Local).AddTicks(8436));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 13, 59, 57, 282, DateTimeKind.Local).AddTicks(5684));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 13, 59, 57, 279, DateTimeKind.Local).AddTicks(4771));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 13, 59, 57, 282, DateTimeKind.Local).AddTicks(2165));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 13, 59, 57, 280, DateTimeKind.Local).AddTicks(371));

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_GeneralSettingsConfigurationsId1",
                table: "JobVacancy",
                column: "GeneralSettingsConfigurationsId1");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_InterviewAssessmentWeightageConfigurationsId1",
                table: "JobVacancy",
                column: "InterviewAssessmentWeightageConfigurationsId1");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_InterviewEvaluationTemplateConfigurationsId1",
                table: "JobVacancy",
                column: "InterviewEvaluationTemplateConfigurationsId1");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurationsId1",
                table: "JobVacancy",
                column: "ParamAppliedDuringSmartMatchJobConfigurationsId1");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_SLARequirementsConfigurationsId1",
                table: "JobVacancy",
                column: "SLARequirementsConfigurationsId1");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_ScoringEngineConfigurationsId1",
                table: "JobVacancy",
                column: "ScoringEngineConfigurationsId1");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_SmartJobMatchingNotificationsConfigurationsId1",
                table: "JobVacancy",
                column: "SmartJobMatchingNotificationsConfigurationsId1");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_TieBreakCriteriaConfigurationsId1",
                table: "JobVacancy",
                column: "TieBreakCriteriaConfigurationsId1");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeesJobVacancies_EmployeeId1",
                table: "EmployeesJobVacancies",
                column: "EmployeeId1");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeesJobVacancies_JobVacancyId1",
                table: "EmployeesJobVacancies",
                column: "JobVacancyId1");

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_GeneralSettingsConfigurations_GeneralSettingsConfigurationsId1",
                table: "JobVacancy",
                column: "GeneralSettingsConfigurationsId1",
                principalTable: "GeneralSettingsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_InterviewAssessmentWeightageConfigurations_InterviewAssessmentWeightageConfigurationsId1",
                table: "JobVacancy",
                column: "InterviewAssessmentWeightageConfigurationsId1",
                principalTable: "InterviewAssessmentWeightageConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_InterviewEvaluationTemplateConfigurations_InterviewEvaluationTemplateConfigurationsId1",
                table: "JobVacancy",
                column: "InterviewEvaluationTemplateConfigurationsId1",
                principalTable: "InterviewEvaluationTemplateConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurations_ParamAppliedDuringSmartMatchJobConfigurationsId1",
                table: "JobVacancy",
                column: "ParamAppliedDuringSmartMatchJobConfigurationsId1",
                principalTable: "ParamAppliedDuringSmartMatchJobConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_SLARequirementsConfigurations_SLARequirementsConfigurationsId1",
                table: "JobVacancy",
                column: "SLARequirementsConfigurationsId1",
                principalTable: "SLARequirementsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_ScoringEngineConfigurations_ScoringEngineConfigurationsId1",
                table: "JobVacancy",
                column: "ScoringEngineConfigurationsId1",
                principalTable: "ScoringEngineConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_SmartJobMatchingNotificationsConfigurations_SmartJobMatchingNotificationsConfigurationsId1",
                table: "JobVacancy",
                column: "SmartJobMatchingNotificationsConfigurationsId1",
                principalTable: "SmartJobMatchingNotificationsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_TieBreakCriteriaConfigurations_TieBreakCriteriaConfigurationsId1",
                table: "JobVacancy",
                column: "TieBreakCriteriaConfigurationsId1",
                principalTable: "TieBreakCriteriaConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_GeneralSettingsConfigurations_GeneralSettingsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_InterviewAssessmentWeightageConfigurations_InterviewAssessmentWeightageConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_InterviewEvaluationTemplateConfigurations_InterviewEvaluationTemplateConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurations_ParamAppliedDuringSmartMatchJobConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_SLARequirementsConfigurations_SLARequirementsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_ScoringEngineConfigurations_ScoringEngineConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_SmartJobMatchingNotificationsConfigurations_SmartJobMatchingNotificationsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_TieBreakCriteriaConfigurations_TieBreakCriteriaConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropTable(
                name: "EmployeesJobVacancies");

            migrationBuilder.DropTable(
                name: "EmployeeProfile");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_GeneralSettingsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_InterviewAssessmentWeightageConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_InterviewEvaluationTemplateConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_SLARequirementsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_ScoringEngineConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_SmartJobMatchingNotificationsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_TieBreakCriteriaConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GeneralSettingsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GeneralSettingsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "InterviewAssessmentWeightageConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "InterviewEvaluationTemplateConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SLARequirementsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SLARequirementsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "ScoringEngineConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "ScoringEngineConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SmartJobMatchingNotificationsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "TieBreakCriteriaConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "TieBreakCriteriaConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 391, DateTimeKind.Local).AddTicks(3198));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 390, DateTimeKind.Local).AddTicks(9343));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 391, DateTimeKind.Local).AddTicks(6449));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 392, DateTimeKind.Local).AddTicks(763));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 392, DateTimeKind.Local).AddTicks(7239));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 390, DateTimeKind.Local).AddTicks(1681));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 392, DateTimeKind.Local).AddTicks(4068));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 390, DateTimeKind.Local).AddTicks(5918));
        }
    }
}
