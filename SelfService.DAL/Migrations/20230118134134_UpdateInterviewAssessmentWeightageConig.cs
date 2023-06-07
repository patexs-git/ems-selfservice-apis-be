using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateInterviewAssessmentWeightageConig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "PersonalInterviews",
                table: "InterviewAssessmentWeightageConfigurations",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<float>(
                name: "EvaluationsTechnicalAndBehavioral",
                table: "InterviewAssessmentWeightageConfigurations",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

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
                columns: new[] { "CreatedDate", "EvaluationsTechnicalAndBehavioral", "PersonalInterviews" },
                values: new object[] { new DateTime(2023, 1, 18, 15, 41, 33, 649, DateTimeKind.Local).AddTicks(3354), 30f, 70f });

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
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 41, 33, 648, DateTimeKind.Local).AddTicks(4793));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "PersonalInterviews",
                table: "InterviewAssessmentWeightageConfigurations",
                type: "int",
                nullable: false,
                oldClrType: typeof(float));

            migrationBuilder.AlterColumn<int>(
                name: "EvaluationsTechnicalAndBehavioral",
                table: "InterviewAssessmentWeightageConfigurations",
                type: "int",
                nullable: false,
                oldClrType: typeof(float));

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 14, 11, 0, 815, DateTimeKind.Local).AddTicks(4340));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                columns: new[] { "CreatedDate", "EvaluationsTechnicalAndBehavioral", "PersonalInterviews" },
                values: new object[] { new DateTime(2023, 1, 18, 14, 11, 0, 814, DateTimeKind.Local).AddTicks(2354), 30, 70 });

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 14, 11, 0, 816, DateTimeKind.Local).AddTicks(1538));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 14, 11, 0, 817, DateTimeKind.Local).AddTicks(618));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 14, 11, 0, 818, DateTimeKind.Local).AddTicks(5101));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 14, 11, 0, 809, DateTimeKind.Local).AddTicks(8276));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 14, 11, 0, 817, DateTimeKind.Local).AddTicks(7639));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 14, 11, 0, 813, DateTimeKind.Local).AddTicks(3598));
        }
    }
}
