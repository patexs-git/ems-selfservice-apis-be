using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateTieBreakConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "TotalPercentageYearOfExperienceInZatca",
                table: "TieBreakCriteriaConfigurations",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<float>(
                name: "TotalPercentageOfLevelEducation",
                table: "TieBreakCriteriaConfigurations",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<float>(
                name: "AveragePercentagePerformanceLastTwoYear",
                table: "TieBreakCriteriaConfigurations",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 53, 9, 604, DateTimeKind.Local).AddTicks(2452));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 53, 9, 603, DateTimeKind.Local).AddTicks(5701));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 53, 9, 604, DateTimeKind.Local).AddTicks(8152));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 53, 9, 605, DateTimeKind.Local).AddTicks(5545));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 53, 9, 606, DateTimeKind.Local).AddTicks(7827));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 53, 9, 602, DateTimeKind.Local).AddTicks(2113));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 53, 9, 606, DateTimeKind.Local).AddTicks(1516));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                columns: new[] { "AveragePercentagePerformanceLastTwoYear", "CreatedDate", "TotalPercentageOfLevelEducation", "TotalPercentageYearOfExperienceInZatca" },
                values: new object[] { 40f, new DateTime(2023, 1, 18, 15, 53, 9, 602, DateTimeKind.Local).AddTicks(9689), 30f, 30f });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TotalPercentageYearOfExperienceInZatca",
                table: "TieBreakCriteriaConfigurations",
                type: "int",
                nullable: false,
                oldClrType: typeof(float));

            migrationBuilder.AlterColumn<int>(
                name: "TotalPercentageOfLevelEducation",
                table: "TieBreakCriteriaConfigurations",
                type: "int",
                nullable: false,
                oldClrType: typeof(float));

            migrationBuilder.AlterColumn<int>(
                name: "AveragePercentagePerformanceLastTwoYear",
                table: "TieBreakCriteriaConfigurations",
                type: "int",
                nullable: false,
                oldClrType: typeof(float));

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 41, 33, 650, DateTimeKind.Local).AddTicks(2567));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 41, 33, 649, DateTimeKind.Local).AddTicks(3354));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 41, 33, 650, DateTimeKind.Local).AddTicks(9162));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 41, 33, 651, DateTimeKind.Local).AddTicks(5791));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 41, 33, 652, DateTimeKind.Local).AddTicks(5998));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 41, 33, 647, DateTimeKind.Local).AddTicks(8096));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 41, 33, 652, DateTimeKind.Local).AddTicks(999));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                columns: new[] { "AveragePercentagePerformanceLastTwoYear", "CreatedDate", "TotalPercentageOfLevelEducation", "TotalPercentageYearOfExperienceInZatca" },
                values: new object[] { 40, new DateTime(2023, 1, 18, 15, 41, 33, 648, DateTimeKind.Local).AddTicks(4793), 30, 30 });
        }
    }
}
