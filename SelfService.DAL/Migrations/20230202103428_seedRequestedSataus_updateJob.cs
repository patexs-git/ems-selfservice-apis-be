using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class seedRequestedSataus_updateJob : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AlterColumn<Guid>(
                name: "TieBreakCriteriaConfigurationsId",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ScoringEngineConfigurationsId",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SLARequirementsConfigurationsId",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "GeneralSettingsConfigurationsId",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 34, 25, 171, DateTimeKind.Local).AddTicks(4488));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 34, 25, 169, DateTimeKind.Local).AddTicks(8218));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 34, 25, 172, DateTimeKind.Local).AddTicks(6113));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 34, 25, 174, DateTimeKind.Local).AddTicks(2948));

            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "Id", "NameAr", "NameEn", "ParentId", "StatusCode", "StatusColor" },
                values: new object[] { 18, "تحت الطلب", "Requested", null, "REQUESTED", "ORANGE" });

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 34, 25, 176, DateTimeKind.Local).AddTicks(6588));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 34, 25, 165, DateTimeKind.Local).AddTicks(9873));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 34, 25, 175, DateTimeKind.Local).AddTicks(5470));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 34, 25, 167, DateTimeKind.Local).AddTicks(4278));

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_GeneralSettingsConfigurations_GeneralSettingsConfigurationsId",
                table: "JobVacancy",
                column: "GeneralSettingsConfigurationsId",
                principalTable: "GeneralSettingsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_InterviewAssessmentWeightageConfigurations_InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy",
                column: "InterviewAssessmentWeightageConfigurationsId",
                principalTable: "InterviewAssessmentWeightageConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_InterviewEvaluationTemplateConfigurations_InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy",
                column: "InterviewEvaluationTemplateConfigurationsId",
                principalTable: "InterviewEvaluationTemplateConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_ParamAppliedDuringSmartMatchJobConfigurations_ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy",
                column: "ParamAppliedDuringSmartMatchJobConfigurationsId",
                principalTable: "ParamAppliedDuringSmartMatchJobConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_SLARequirementsConfigurations_SLARequirementsConfigurationsId",
                table: "JobVacancy",
                column: "SLARequirementsConfigurationsId",
                principalTable: "SLARequirementsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_ScoringEngineConfigurations_ScoringEngineConfigurationsId",
                table: "JobVacancy",
                column: "ScoringEngineConfigurationsId",
                principalTable: "ScoringEngineConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_SmartJobMatchingNotificationsConfigurations_SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy",
                column: "SmartJobMatchingNotificationsConfigurationsId",
                principalTable: "SmartJobMatchingNotificationsConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_TieBreakCriteriaConfigurations_TieBreakCriteriaConfigurationsId",
                table: "JobVacancy",
                column: "TieBreakCriteriaConfigurationsId",
                principalTable: "TieBreakCriteriaConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.DeleteData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.AlterColumn<Guid>(
                name: "TieBreakCriteriaConfigurationsId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SmartJobMatchingNotificationsConfigurationsId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ScoringEngineConfigurationsId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SLARequirementsConfigurationsId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ParamAppliedDuringSmartMatchJobConfigurationsId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "InterviewEvaluationTemplateConfigurationsId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "InterviewAssessmentWeightageConfigurationsId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "GeneralSettingsConfigurationsId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 31, 14, 48, 55, 818, DateTimeKind.Local).AddTicks(2265));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 31, 14, 48, 55, 817, DateTimeKind.Local).AddTicks(4666));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 31, 14, 48, 55, 818, DateTimeKind.Local).AddTicks(6508));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 31, 14, 48, 55, 819, DateTimeKind.Local).AddTicks(4191));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 31, 14, 48, 55, 820, DateTimeKind.Local).AddTicks(3722));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 31, 14, 48, 55, 816, DateTimeKind.Local).AddTicks(2250));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 31, 14, 48, 55, 819, DateTimeKind.Local).AddTicks(9175));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 31, 14, 48, 55, 816, DateTimeKind.Local).AddTicks(9985));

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
    }
}
