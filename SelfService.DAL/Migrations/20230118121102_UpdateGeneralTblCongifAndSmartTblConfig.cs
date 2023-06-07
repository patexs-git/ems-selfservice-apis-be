using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateGeneralTblCongifAndSmartTblConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "CompetencyMatchPercentage",
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<float>(
                name: "JobVacanciesInCurrnetDept",
                table: "GeneralSettingsConfigurations",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                columns: new[] { "CreatedDate", "JobVacanciesInCurrnetDept" },
                values: new object[] { new DateTime(2023, 1, 18, 14, 11, 0, 815, DateTimeKind.Local).AddTicks(4340), 15f });

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 18, 14, 11, 0, 814, DateTimeKind.Local).AddTicks(2354));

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
                columns: new[] { "CompetencyMatchPercentage", "CreatedDate" },
                values: new object[] { 3f, new DateTime(2023, 1, 18, 14, 11, 0, 817, DateTimeKind.Local).AddTicks(618) });

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"),
                columns: new[] { "CreatedDate", "SLARequirementDetails" },
                values: new object[] { new DateTime(2023, 1, 18, 14, 11, 0, 818, DateTimeKind.Local).AddTicks(5101), "[{\"activity\":{\"id\":\"1\",\"nameAr\":\"Verify vacancy (close if not correct) or publish\",\"nameEn\":\"Verify vacancy (close if not correct) or publish\"},\"activityOwner\":{\"id\":\"1\",\"nameAr\":\"HR business partner\",\"nameEn\":\"HR business partner\"},\"escalTo\":{\"id\":\"1\",\"nameAr\":\"To HRBP Director\",\"nameEn\":\"To HRBP Director\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"2\",\"nameAr\":\"Approval\",\"nameEn\":\"Approval\"},\"activityOwner\":{\"id\":\"2\",\"nameAr\":\"Current manager\",\"nameEn\":\"Current manager\"},\"escalTo\":{\"id\":\"2\",\"nameAr\":\"HRBP + Sourcing & Assessment Director & HRBP\",\"nameEn\":\"HRBP + Sourcing & Assessment Director & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"3\",\"nameAr\":\"Review/finalize the ranking\",\"nameEn\":\"Review/finalize the ranking\"},\"activityOwner\":{\"id\":\"3\",\"nameAr\":\"Current manager\",\"nameEn\":\"Current manager\"},\"escalTo\":{\"id\":\"3\",\"nameAr\":\"HRBP + Sourcing & Assessment Director & HRBP\",\"nameEn\":\"HRBP + Sourcing & Assessment Director & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},\"activity\":{\"id\":\"4\",\"nameAr\":\"Behavioural Assessment\",\"nameEn\":\"Behavioural Assessment\"},\"activityOwner\":{\"id\":\"4\",\"nameAr\":\"Recruiter/Zatca academy\",\"nameEn\":\"Recruiter/Zatca academy\"},\"escalTo\":{\"id\":\"4\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"5\",\"nameAr\":\"Interview Process\",\"nameEn\":\"Interview Process\"},\"activityOwner\":{\"id\":\"5\",\"nameAr\":\"Recruiter\",\"nameEn\":\"Recruiter\"},\"escalTo\":{\"id\":\"5\",\"nameAr\":\"Sourcing & Assessment Director & HRBP\",\"nameEn\":\"Sourcing & Assessment Director & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"6\",\"nameAr\":\"Rank and select profile for approval\",\"nameEn\":\"Rank and select profile for approval\"},\"activityOwner\":{\"id\":\"6\",\"nameAr\":\"Hiring manager\",\"nameEn\":\"Hiring manager\"},\"escalTo\":{\"id\":\"6\",\"nameAr\":\"GM of hiring manager & HRBP\",\"nameEn\":\"GM of hiring manager & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"7\",\"nameAr\":\"Review request and approval\",\"nameEn\":\"Review request and approval\"},\"activityOwner\":{\"id\":\"7\",\"nameAr\":\"GM of hiring manager\",\"nameEn\":\"GM of hiring manager\"},\"escalTo\":{\"id\":\"7\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"8\",\"nameAr\":\"Review request\",\"nameEn\":\"Review request\"},\"activityOwner\":{\"id\":\"8\",\"nameAr\":\"Deputy governor of hiring manager\",\"nameEn\":\"Deputy governor of hiring manager\"},\"escalTo\":{\"id\":\"8\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"9\",\"nameAr\":\"Execute the security clearance\",\"nameEn\":\"Execute the security clearance\"},\"activityOwner\":{\"id\":\"9\",\"nameAr\":\"Security team\",\"nameEn\":\"Security team\"},\"escalTo\":{\"id\":\"9\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"10\",\"nameAr\":\"Update compensation data\",\"nameEn\":\"Update compensation data\"},\"activityOwner\":{\"id\":\"10\",\"nameAr\":\"Compensation team\",\"nameEn\":\"Compensation team\"},\"escalTo\":{\"id\":\"10\",\"nameAr\":\"Compensation director & HRBP\",\"nameEn\":\"Compensation director & HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"11\",\"nameAr\":\"Approval compensation\",\"nameEn\":\"Approval compensation\"},\"activityOwner\":{\"id\":\"11\",\"nameAr\":\"Compensation manager\",\"nameEn\":\"Compensation manager\"},\"escalTo\":{\"id\":\"11\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"12\",\"nameAr\":\"Review and approve\",\"nameEn\":\"Review and approve\"},\"activityOwner\":{\"id\":\"12\",\"nameAr\":\"GM of talent performance\",\"nameEn\":\"GM of talent performance\"},\"escalTo\":{\"id\":\"12\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"13\",\"nameAr\":\"Approval\",\"nameEn\":\"Approval\"},\"activityOwner\":{\"id\":\"13\",\"nameAr\":\"Deputy governor-HC\",\"nameEn\":\"Deputy governor-HC\"},\"escalTo\":{\"id\":\"13\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"14\",\"nameAr\":\"Approval\",\"nameEn\":\"Approval\"},\"activityOwner\":{\"id\":\"14\",\"nameAr\":\"Governor\",\"nameEn\":\"Governor\"},\"escalTo\":{\"id\":\"14\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"15\",\"nameAr\":\"Review\",\"nameEn\":\"Review\"},\"activityOwner\":{\"id\":\"15\",\"nameAr\":\"Deputy governor of hiring anager\",\"nameEn\":\"Deputy governor of hiring anager\"},\"escalTo\":{\"id\":\"15\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false},{\"activity\":{\"id\":\"16\",\"nameAr\":\"Decide for further action\",\"nameEn\":\"Decide for further action\"},\"activityOwner\":{\"id\":\"16\",\"nameAr\":\"Hiring manager\",\"nameEn\":\"Hiring manager\"},\"escalTo\":{\"id\":\"16\",\"nameAr\":\"HRBP\",\"nameEn\":\"HRBP\"},\"timeInWorkDay\":0,\"isActive\":false}]" });

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"),
                columns: new[] { "CreatedDate", "ScoringEnginConfigDetail" },
                values: new object[] { new DateTime(2023, 1, 18, 14, 11, 0, 809, DateTimeKind.Local).AddTicks(8276), "{\"location\": {\"locTypeAValue\":25,\"locTypeBValu\":15,\"locTypeCValue\":9},\"commitAndDiscipline\":{\"commitAndDisciplineOneValue\":40,\"commitAndDisciplineTwoValue\":30,\"commitAndDisciplineThreeValue\":20},\"durationTheServiceSite\":{\"durationTheServiceSiteLessFiveValue\":10,\"durationTheServiceSiteUpFiveValue\":20,\"durationTheServiceSiteUpEightValue\":15},\"perfomEval\":{\"perfomEvalRateOneValue\":10,\"perfomEvalRateTwoValue\":15,\"perfomEvalRateThreeValue\":10,\"perfomEvalRateFourValue\":0,\"perfomEvalRateFiveValue\":5}}" });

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CompetencyMatchPercentage",
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                type: "int",
                nullable: false,
                oldClrType: typeof(float));

            migrationBuilder.AlterColumn<int>(
                name: "JobVacanciesInCurrnetDept",
                table: "GeneralSettingsConfigurations",
                type: "int",
                nullable: false,
                oldClrType: typeof(float));

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                columns: new[] { "CreatedDate", "JobVacanciesInCurrnetDept" },
                values: new object[] { new DateTime(2023, 1, 10, 0, 26, 11, 973, DateTimeKind.Local).AddTicks(8126), 15 });

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 10, 0, 26, 11, 973, DateTimeKind.Local).AddTicks(1184));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 10, 0, 26, 11, 974, DateTimeKind.Local).AddTicks(2409));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                columns: new[] { "CompetencyMatchPercentage", "CreatedDate" },
                values: new object[] { 3, new DateTime(2023, 1, 10, 0, 26, 11, 974, DateTimeKind.Local).AddTicks(7448) });

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"),
                columns: new[] { "CreatedDate", "SLARequirementDetails" },
                values: new object[] { new DateTime(2023, 1, 10, 0, 26, 11, 975, DateTimeKind.Local).AddTicks(5778), @"[{""activity"":{""id"":""1"",""nameAr"":""Verify vacancy (close if not correct) or publish"",""nameEn"":""Verify vacancy (close if not correct) or publish""},""activityOwner"":{""id"":""1"",""nameAr"":""HR business partner"",""nameEn"":""HR business partner""},""escalTo"":{""id"":""1"",""nameAr"":""To HRBP Director"",""nameEn"":""To HRBP Director""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""2"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""2"",""nameAr"":""Current manager"",""nameEn"":""Current manager""},""escalTo"":{""id"":""2"",""nameAr"":""HRBP + Sourcing & Assessment Director & HRBP"",""nameEn"":""HRBP + Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""3"",""nameAr"":""Review/finalize the ranking"",""nameEn"":""Review/finalize the ranking""},""activityOwner"":{""id"":""3"",""nameAr"":""Current manager"",""nameEn"":""Current manager""},""escalTo"":{""id"":""3"",""nameAr"":""HRBP + Sourcing & Assessment Director & HRBP"",""nameEn"":""HRBP + Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},""activity"":{""id"":""4"",""nameAr"":""Behavioural Assessment"",""nameEn"":""Behavioural Assessment""},""activityOwner"":{""id"":""4"",""nameAr"":""Recruiter/Zatca academy"",""nameEn"":""Recruiter/Zatca academy""},""escalTo"":{""id"":""4"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""5"",""nameAr"":""Interview Process"",""nameEn"":""Interview Process""},""activityOwner"":{""id"":""5"",""nameAr"":""Recruiter"",""nameEn"":""Recruiter""},""escalTo"":{""id"":""5"",""nameAr"":""Sourcing & Assessment Director & HRBP"",""nameEn"":""Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""6"",""nameAr"":""Rank and select profile for approval"",""nameEn"":""Rank and select profile for approval""},""activityOwner"":{""id"":""6"",""nameAr"":""Hiring manager"",""nameEn"":""Hiring manager""},""escalTo"":{""id"":""6"",""nameAr"":""GM of hiring manager & HRBP"",""nameEn"":""GM of hiring manager & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""7"",""nameAr"":""Review request and approval"",""nameEn"":""Review request and approval""},""activityOwner"":{""id"":""7"",""nameAr"":""GM of hiring manager"",""nameEn"":""GM of hiring manager""},""escalTo"":{""id"":""7"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""8"",""nameAr"":""Review request"",""nameEn"":""Review request""},""activityOwner"":{""id"":""8"",""nameAr"":""Deputy governor of hiring manager"",""nameEn"":""Deputy governor of hiring manager""},""escalTo"":{""id"":""8"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""9"",""nameAr"":""Execute the security clearance"",""nameEn"":""Execute the security clearance""},""activityOwner"":{""id"":""9"",""nameAr"":""Security team"",""nameEn"":""Security team""},""escalTo"":{""id"":""9"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""10"",""nameAr"":""Update compensation data"",""nameEn"":""Update compensation data""},""activityOwner"":{""id"":""10"",""nameAr"":""Compensation team"",""nameEn"":""Compensation team""},""escalTo"":{""id"":""10"",""nameAr"":""Compensation director & HRBP"",""nameEn"":""Compensation director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""11"",""nameAr"":""Approval compensation"",""nameEn"":""Approval compensation""},""activityOwner"":{""id"":""11"",""nameAr"":""Compensation manager"",""nameEn"":""Compensation manager""},""escalTo"":{""id"":""11"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""12"",""nameAr"":""Review and approve"",""nameEn"":""Review and approve""},""activityOwner"":{""id"":""12"",""nameAr"":""GM of talent performance"",""nameEn"":""GM of talent performance""},""escalTo"":{""id"":""12"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""13"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""13"",""nameAr"":""Deputy governor-HC"",""nameEn"":""Deputy governor-HC""},""escalTo"":{""id"":""13"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""14"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""14"",""nameAr"":""Governor"",""nameEn"":""Governor""},""escalTo"":{""id"":""14"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""15"",""nameAr"":""Review"",""nameEn"":""Review""},""activityOwner"":{""id"":""15"",""nameAr"":""Deputy governor of hiring anager"",""nameEn"":""Deputy governor of hiring anager""},""escalTo"":{""id"":""15"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""16"",""nameAr"":""Decide for further action"",""nameEn"":""Decide for further action""},""activityOwner"":{""id"":""16"",""nameAr"":""Hiring manager"",""nameEn"":""Hiring manager""},""escalTo"":{""id"":""16"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false}]
" });

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"),
                columns: new[] { "CreatedDate", "ScoringEnginConfigDetail" },
                values: new object[] { new DateTime(2023, 1, 10, 0, 26, 11, 971, DateTimeKind.Local).AddTicks(7083), "{\"location\":{\"locTypeAValue\":9,\"locTypeBValu\":15,\"locTypeCValue\":25,\"locTypeBValue\":15},\"commitAndDiscipline\":{\"commitAndDisciplineOneValue\":5,\"commitAndDisciplineTwoValue\":10,\"commitAndDisciplineThreeValue\":15},\"durationTheServiceSite\":{\"durationTheServiceSiteLessFiveValue\":10,\"durationTheServiceSiteUpFiveValue\":15,\"durationTheServiceSiteUpEightValue\":20},\"perfomEval\":{\"perfomEvalRateOneValue\":10,\"perfomEvalRateTwoValue\":10,\"perfomEvalRateThreeValue\":20,\"perfomEvalRateFourValue\":30,\"perfomEvalRateFiveValue\":5}}" });

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 10, 0, 26, 11, 975, DateTimeKind.Local).AddTicks(1497));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 10, 0, 26, 11, 972, DateTimeKind.Local).AddTicks(4158));
        }
    }
}
