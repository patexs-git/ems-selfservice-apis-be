using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateJob_Post_Sla_Status : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PostingStatusAR",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostingStatusEN",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PostingStatusId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlaStatusAR",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlaStatusEN",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SlaStatusId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 52, 40, 655, DateTimeKind.Local).AddTicks(5761));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 52, 40, 654, DateTimeKind.Local).AddTicks(2933));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 52, 40, 656, DateTimeKind.Local).AddTicks(5823));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 52, 40, 657, DateTimeKind.Local).AddTicks(8719));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 52, 40, 659, DateTimeKind.Local).AddTicks(9192));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 52, 40, 651, DateTimeKind.Local).AddTicks(770));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 52, 40, 658, DateTimeKind.Local).AddTicks(9545));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 2, 2, 12, 52, 40, 652, DateTimeKind.Local).AddTicks(4838));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PostingStatusAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "PostingStatusEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "PostingStatusId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SlaStatusAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SlaStatusEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SlaStatusId",
                table: "JobVacancy");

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
        }
    }
}
