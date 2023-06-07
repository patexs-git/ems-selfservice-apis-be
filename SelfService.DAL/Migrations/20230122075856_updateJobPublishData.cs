using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateJobPublishData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"));

            migrationBuilder.DeleteData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"));

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDatePosting",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<bool>(
                name: "Interview",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDatePosting",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<bool>(
                name: "Assessment",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 9, 58, 54, 628, DateTimeKind.Local).AddTicks(3258));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 9, 58, 54, 627, DateTimeKind.Local).AddTicks(3579));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                columns: new[] { "CreatedDate", "InterviewTempDetails" },
                values: new object[] { new DateTime(2023, 1, 22, 9, 58, 54, 629, DateTimeKind.Local).AddTicks(918), "" });

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 9, 58, 54, 630, DateTimeKind.Local).AddTicks(1368));

            migrationBuilder.InsertData(
                table: "SLARequirementsConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "SLARequirementDetails" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"), null, null, new DateTime(2023, 1, 22, 9, 58, 54, 632, DateTimeKind.Local).AddTicks(5363), false, null, null, null, "" });

            migrationBuilder.InsertData(
                table: "ScoringEngineConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "ScoringEnginConfigDetail" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"), null, null, new DateTime(2023, 1, 22, 9, 58, 54, 625, DateTimeKind.Local).AddTicks(4826), false, null, null, null, "" });

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 9, 58, 54, 631, DateTimeKind.Local).AddTicks(6527));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                columns: new[] { "CreatedDate", "TieBreakCriteriaConfigDetail" },
                values: new object[] { new DateTime(2023, 1, 22, 9, 58, 54, 626, DateTimeKind.Local).AddTicks(4302), "" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"));

            migrationBuilder.DeleteData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"));

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDatePosting",
                table: "JobVacancy",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Interview",
                table: "JobVacancy",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDatePosting",
                table: "JobVacancy",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Assessment",
                table: "JobVacancy",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);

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
                columns: new[] { "CreatedDate", "InterviewTempDetails" },
                values: new object[] { new DateTime(2023, 1, 18, 15, 53, 9, 604, DateTimeKind.Local).AddTicks(8152), "[{\"number\":1,\"points \":0,\"question\":\"\",\"technical\":false}]" });

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 15, 53, 9, 605, DateTimeKind.Local).AddTicks(5545));

            migrationBuilder.InsertData(
                table: "SLARequirementsConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "SLARequirementDetails" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"), null, null, new DateTime(2023, 1, 18, 15, 53, 9, 606, DateTimeKind.Local).AddTicks(7827), false, null, null, null, "[{\"activity\":{\"id\":\"1\",\"nameAr\":\"Verify vacancy (close if not correct) or publish\",\"nameEn\":\"Verify vacancy (close if not correct) or publish\"},\"activityOwner\":{\"id\":\"1\",\"nameAr\":\"HR business partner\",\"nameEn\":\"HR business partner\"},\"escalTo\":{\"id\":\"1\",\"nameAr\":\"To HRBP Director\",\"nameEn\":\"To HRBP Director\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"2\",\"nameAr\":\"Approval\",\"nameEn\":\"Approval\"},\"activityOwner\":{\"id\":\"2\",\"nameAr\":\"Current manager\",\"nameEn\":\"Current manager\"},\"escalTo\":{\"id\":\"2\",\"nameAr\":\"HRBP + Sourcing & Assessment Director & HRBP\",\"nameEn\":\"HRBP + Sourcing & Assessment Director & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"3\",\"nameAr\":\"Review/finalize the ranking\",\"nameEn\":\"Review/finalize the ranking\"},\"activityOwner\":{\"id\":\"3\",\"nameAr\":\"Current manager\",\"nameEn\":\"Current manager\"},\"escalTo\":{\"id\":\"3\",\"nameAr\":\"HRBP + Sourcing & Assessment Director & HRBP\",\"nameEn\":\"HRBP + Sourcing & Assessment Director & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},\"activity\":{\"id\":\"4\",\"nameAr\":\"Behavioural Assessment\",\"nameEn\":\"Behavioural Assessment\"},\"activityOwner\":{\"id\":\"4\",\"nameAr\":\"Recruiter/Zatca academy\",\"nameEn\":\"Recruiter/Zatca academy\"},\"escalTo\":{\"id\":\"4\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"5\",\"nameAr\":\"Interview Process\",\"nameEn\":\"Interview Process\"},\"activityOwner\":{\"id\":\"5\",\"nameAr\":\"Recruiter\",\"nameEn\":\"Recruiter\"},\"escalTo\":{\"id\":\"5\",\"nameAr\":\"Sourcing & Assessment Director & HRBP\",\"nameEn\":\"Sourcing & Assessment Director & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"6\",\"nameAr\":\"Rank and select profile for approval\",\"nameEn\":\"Rank and select profile for approval\"},\"activityOwner\":{\"id\":\"6\",\"nameAr\":\"Hiring manager\",\"nameEn\":\"Hiring manager\"},\"escalTo\":{\"id\":\"6\",\"nameAr\":\"GM of hiring manager & HRBP\",\"nameEn\":\"GM of hiring manager & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"7\",\"nameAr\":\"Review request and approval\",\"nameEn\":\"Review request and approval\"},\"activityOwner\":{\"id\":\"7\",\"nameAr\":\"GM of hiring manager\",\"nameEn\":\"GM of hiring manager\"},\"escalTo\":{\"id\":\"7\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"8\",\"nameAr\":\"Review request\",\"nameEn\":\"Review request\"},\"activityOwner\":{\"id\":\"8\",\"nameAr\":\"Deputy governor of hiring manager\",\"nameEn\":\"Deputy governor of hiring manager\"},\"escalTo\":{\"id\":\"8\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"9\",\"nameAr\":\"Execute the security clearance\",\"nameEn\":\"Execute the security clearance\"},\"activityOwner\":{\"id\":\"9\",\"nameAr\":\"Security team\",\"nameEn\":\"Security team\"},\"escalTo\":{\"id\":\"9\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"10\",\"nameAr\":\"Update compensation data\",\"nameEn\":\"Update compensation data\"},\"activityOwner\":{\"id\":\"10\",\"nameAr\":\"Compensation team\",\"nameEn\":\"Compensation team\"},\"escalTo\":{\"id\":\"10\",\"nameAr\":\"Compensation director & HRBP\",\"nameEn\":\"Compensation director & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"11\",\"nameAr\":\"Approval compensation\",\"nameEn\":\"Approval compensation\"},\"activityOwner\":{\"id\":\"11\",\"nameAr\":\"Compensation manager\",\"nameEn\":\"Compensation manager\"},\"escalTo\":{\"id\":\"11\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"12\",\"nameAr\":\"Review and approve\",\"nameEn\":\"Review and approve\"},\"activityOwner\":{\"id\":\"12\",\"nameAr\":\"GM of talent performance\",\"nameEn\":\"GM of talent performance\"},\"escalTo\":{\"id\":\"12\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"13\",\"nameAr\":\"Approval\",\"nameEn\":\"Approval\"},\"activityOwner\":{\"id\":\"13\",\"nameAr\":\"Deputy governor-HC\",\"nameEn\":\"Deputy governor-HC\"},\"escalTo\":{\"id\":\"13\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"14\",\"nameAr\":\"Approval\",\"nameEn\":\"Approval\"},\"activityOwner\":{\"id\":\"14\",\"nameAr\":\"Governor\",\"nameEn\":\"Governor\"},\"escalTo\":{\"id\":\"14\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"15\",\"nameAr\":\"Review\",\"nameEn\":\"Review\"},\"activityOwner\":{\"id\":\"15\",\"nameAr\":\"Deputy governor of hiring anager\",\"nameEn\":\"Deputy governor of hiring anager\"},\"escalTo\":{\"id\":\"15\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"16\",\"nameAr\":\"Decide for further action\",\"nameEn\":\"Decide for further action\"},\"activityOwner\":{\"id\":\"16\",\"nameAr\":\"Hiring manager\",\"nameEn\":\"Hiring manager\"},\"escalTo\":{\"id\":\"16\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false}]" });

            migrationBuilder.InsertData(
                table: "ScoringEngineConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "ScoringEnginConfigDetail" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"), null, null, new DateTime(2023, 1, 18, 15, 53, 9, 602, DateTimeKind.Local).AddTicks(2113), false, null, null, null, "{\"location\": {\"locTypeAValue\":25,\"locTypeBValu\":15,\"locTypeCValue\":9},\"commitAndDiscipline\":{\"commitAndDisciplineOneValue\":40,\"commitAndDisciplineTwoValue\":30,\"commitAndDisciplineThreeValue\":20},\"durationTheServiceSite\":{\"durationTheServiceSiteLessFiveValue\":10,\"durationTheServiceSiteUpFiveValue\":20,\"durationTheServiceSiteUpEightValue\":15},\"perfomEval\":{\"perfomEvalRateOneValue\":10,\"perfomEvalRateTwoValue\":15,\"perfomEvalRateThreeValue\":10,\"perfomEvalRateFourValue\":0,\"perfomEvalRateFiveValue\":5}}" });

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
                columns: new[] { "CreatedDate", "TieBreakCriteriaConfigDetail" },
                values: new object[] { new DateTime(2023, 1, 18, 15, 53, 9, 602, DateTimeKind.Local).AddTicks(9689), "{\"mainPercentageTieBreakCriteriaConfig\":{\"totalYearsExperience\":30,\"averagePerformanceInTheLastTwoYears\":40,\"levelEducationPercentage\":30},\"levelEducation\":[],\"yearsExperience\":[]}" });
        }
    }
}
