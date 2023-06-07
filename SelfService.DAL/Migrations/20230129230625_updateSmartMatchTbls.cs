using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateSmartMatchTbls : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeesJobVacancies_EmployeeProfile_EmployeeId1",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeesJobVacancies_JobVacancy_JobVacancyId1",
                table: "EmployeesJobVacancies");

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

            migrationBuilder.DropIndex(
                name: "IX_EmployeesJobVacancies_EmployeeId1",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropIndex(
                name: "IX_EmployeesJobVacancies_JobVacancyId1",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropColumn(
                name: "GeneralSettingsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "InterviewAssessmentWeightageConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "InterviewEvaluationTemplateConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SLARequirementsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "ScoringEngineConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SmartJobMatchingNotificationsConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "TieBreakCriteriaConfigurationsId1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EmployeeId1",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropColumn(
                name: "JobVacancyId1",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "EmployeeProfile");

            migrationBuilder.AlterColumn<Guid>(
                name: "TieBreakCriteriaConfigurationsId",
                table: "JobVacancy",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ScoringEngineConfigurationsId",
                table: "JobVacancy",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SLARequirementsConfigurationsId",
                table: "JobVacancy",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "GeneralSettingsConfigurationsId",
                table: "JobVacancy",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "JobVacancyId",
                table: "EmployeesJobVacancies",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeId",
                table: "EmployeesJobVacancies",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeCode",
                table: "EmployeesJobVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobVacancycode",
                table: "EmployeesJobVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 15, 6, 23, 723, DateTimeKind.Local).AddTicks(8571));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 15, 6, 23, 723, DateTimeKind.Local).AddTicks(4058));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 15, 6, 23, 724, DateTimeKind.Local).AddTicks(2337));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 15, 6, 23, 724, DateTimeKind.Local).AddTicks(7499));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 15, 6, 23, 725, DateTimeKind.Local).AddTicks(5114));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 15, 6, 23, 722, DateTimeKind.Local).AddTicks(4640));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 15, 6, 23, 725, DateTimeKind.Local).AddTicks(1399));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 15, 6, 23, 722, DateTimeKind.Local).AddTicks(9844));

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_GeneralSettingsConfigurationsId",
                table: "JobVacancy",
                column: "GeneralSettingsConfigurationsId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy",
                column: "InterviewAssessmentWeightageConfigurationsId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy",
                column: "InterviewEvaluationTemplateConfigurationsId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy",
                column: "ParamAppliedDuringSmartMatchJobConfigurationsId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_SLARequirementsConfigurationsId",
                table: "JobVacancy",
                column: "SLARequirementsConfigurationsId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_ScoringEngineConfigurationsId",
                table: "JobVacancy",
                column: "ScoringEngineConfigurationsId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy",
                column: "SmartJobMatchingNotificationsConfigurationsId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_TieBreakCriteriaConfigurationsId",
                table: "JobVacancy",
                column: "TieBreakCriteriaConfigurationsId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeesJobVacancies_EmployeeId",
                table: "EmployeesJobVacancies",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeesJobVacancies_JobVacancyId",
                table: "EmployeesJobVacancies",
                column: "JobVacancyId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeesJobVacancies_EmployeeProfile_EmployeeId",
                table: "EmployeesJobVacancies",
                column: "EmployeeId",
                principalTable: "EmployeeProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeesJobVacancies_JobVacancy_JobVacancyId",
                table: "EmployeesJobVacancies",
                column: "JobVacancyId",
                principalTable: "JobVacancy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_GeneralSettingsConfigurations_GeneralSettingsConfigurationsId",
                table: "JobVacancy",
                column: "GeneralSettingsConfigurationsId",
                principalTable: "GeneralSettingsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_InterviewAssessmentWeightageConfigurations_InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy",
                column: "InterviewAssessmentWeightageConfigurationsId",
                principalTable: "InterviewAssessmentWeightageConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_InterviewEvaluationTemplateConfigurations_InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy",
                column: "InterviewEvaluationTemplateConfigurationsId",
                principalTable: "InterviewEvaluationTemplateConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurations_ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy",
                column: "ParamAppliedDuringSmartMatchJobConfigurationsId",
                principalTable: "ParamAppliedDuringSmartMatchJobConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_SLARequirementsConfigurations_SLARequirementsConfigurationsId",
                table: "JobVacancy",
                column: "SLARequirementsConfigurationsId",
                principalTable: "SLARequirementsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_ScoringEngineConfigurations_ScoringEngineConfigurationsId",
                table: "JobVacancy",
                column: "ScoringEngineConfigurationsId",
                principalTable: "ScoringEngineConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_SmartJobMatchingNotificationsConfigurations_SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy",
                column: "SmartJobMatchingNotificationsConfigurationsId",
                principalTable: "SmartJobMatchingNotificationsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_TieBreakCriteriaConfigurations_TieBreakCriteriaConfigurationsId",
                table: "JobVacancy",
                column: "TieBreakCriteriaConfigurationsId",
                principalTable: "TieBreakCriteriaConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeesJobVacancies_EmployeeProfile_EmployeeId",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeesJobVacancies_JobVacancy_JobVacancyId",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_GeneralSettingsConfigurations_GeneralSettingsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_InterviewAssessmentWeightageConfigurations_InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_InterviewEvaluationTemplateConfigurations_InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurations_ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_SLARequirementsConfigurations_SLARequirementsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_ScoringEngineConfigurations_ScoringEngineConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_SmartJobMatchingNotificationsConfigurations_SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_TieBreakCriteriaConfigurations_TieBreakCriteriaConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_GeneralSettingsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_SLARequirementsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_ScoringEngineConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_TieBreakCriteriaConfigurationsId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_EmployeesJobVacancies_EmployeeId",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropIndex(
                name: "IX_EmployeesJobVacancies_JobVacancyId",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeCode",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropColumn(
                name: "JobVacancycode",
                table: "EmployeesJobVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeCode",
                table: "EmployeeProfile");

            migrationBuilder.AlterColumn<string>(
                name: "TieBreakCriteriaConfigurationsId",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "ScoringEngineConfigurationsId",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "SLARequirementsConfigurationsId",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "GeneralSettingsConfigurationsId",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<Guid>(
                name: "GeneralSettingsConfigurationsId1",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InterviewAssessmentWeightageConfigurationsId1",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InterviewEvaluationTemplateConfigurationsId1",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId1",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SLARequirementsConfigurationsId1",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ScoringEngineConfigurationsId1",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SmartJobMatchingNotificationsConfigurationsId1",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TieBreakCriteriaConfigurationsId1",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JobVacancyId",
                table: "EmployeesJobVacancies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "EmployeesJobVacancies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId1",
                table: "EmployeesJobVacancies",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "JobVacancyId1",
                table: "EmployeesJobVacancies",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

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
                name: "FK_EmployeesJobVacancies_EmployeeProfile_EmployeeId1",
                table: "EmployeesJobVacancies",
                column: "EmployeeId1",
                principalTable: "EmployeeProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeesJobVacancies_JobVacancy_JobVacancyId1",
                table: "EmployeesJobVacancies",
                column: "JobVacancyId1",
                principalTable: "JobVacancy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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
    }
}
