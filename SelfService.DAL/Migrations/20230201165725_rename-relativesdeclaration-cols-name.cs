using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class renamerelativesdeclarationcolsname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RelativeRelationShipName",
                table: "RelativesDeclaration",
                newName: "RelativeRelationshipName");

            migrationBuilder.RenameColumn(
                name: "RelativeRelationShipId",
                table: "RelativesDeclaration",
                newName: "RelativeRelationshipId");

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: null);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RelativeRelationshipName",
                table: "RelativesDeclaration",
                newName: "RelativeRelationShipName");

            migrationBuilder.RenameColumn(
                name: "RelativeRelationshipId",
                table: "RelativesDeclaration",
                newName: "RelativeRelationShipId");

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
    }
}
