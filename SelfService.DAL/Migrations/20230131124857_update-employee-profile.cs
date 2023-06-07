using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateemployeeprofile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Rank",
                table: "JobApplication",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsAssessmentDone",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonForChangingRank",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Certificate",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderAr",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderEn",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobGrade",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleAr",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleEn",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleId",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationAr",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationEn",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationId",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Major",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalityAr",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalityEn",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalityId",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Qualification",
                table: "EmployeeProfile",
                nullable: true);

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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAssessmentDone",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "ReasonForChangingRank",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Certificate",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "GenderAr",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "GenderEn",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobGrade",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobTitleAr",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobTitleEn",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobTitleId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "LocationAr",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "LocationEn",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "Major",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "NationalityAr",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "NationalityEn",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "NationalityId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "Qualification",
                table: "EmployeeProfile");

            migrationBuilder.AlterColumn<int>(
                name: "Rank",
                table: "JobApplication",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 108, DateTimeKind.Local).AddTicks(947));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 107, DateTimeKind.Local).AddTicks(6335));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 108, DateTimeKind.Local).AddTicks(4658));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 108, DateTimeKind.Local).AddTicks(9865));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 109, DateTimeKind.Local).AddTicks(7925));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 106, DateTimeKind.Local).AddTicks(6595));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 109, DateTimeKind.Local).AddTicks(4270));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 107, DateTimeKind.Local).AddTicks(1554));
        }
    }
}
