using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class seedDateTest2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"));

            migrationBuilder.DeleteData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f980"));

            migrationBuilder.DeleteData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f983"));

            migrationBuilder.DeleteData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f987"));

            migrationBuilder.DeleteData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f998"));

            migrationBuilder.DeleteData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"));

            migrationBuilder.DeleteData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f997"));

            migrationBuilder.DeleteData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f889"));

            migrationBuilder.InsertData(
                table: "GeneralSettingsConfigurations",
                columns: new[] { "Id", "AllowedNumOfJobApplication", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "JobVacanciesInCurrnetDept", "MinNumOfCandidates", "ModifiedById", "ModifiedByName", "ModifiedDate", "NumOfActiveApplicationAtTime" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"), 3, null, null, new DateTime(2023, 1, 10, 0, 26, 11, 973, DateTimeKind.Local).AddTicks(8126), false, 15, 3, null, null, null, 3 });

            migrationBuilder.InsertData(
                table: "InterviewAssessmentWeightageConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "EvaluationsTechnicalAndBehavioral", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "PersonalInterviews" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"), null, null, new DateTime(2023, 1, 10, 0, 26, 11, 973, DateTimeKind.Local).AddTicks(1184), 30, false, null, null, null, 70 });

            migrationBuilder.InsertData(
                table: "InterviewEvaluationTemplateConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "InterviewTempDetails", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"), null, null, new DateTime(2023, 1, 10, 0, 26, 11, 974, DateTimeKind.Local).AddTicks(2409), "[{\"number\":1,\"points \":0,\"question\":\"\",\"technical\":false}]", false, null, null, null });

            migrationBuilder.InsertData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                columns: new[] { "Id", "Competency", "CompetencyMatchPercentage", "CreatedById", "CreatedByName", "CreatedDate", "Education", "IsDeleted", "JobFamily", "ModifiedById", "ModifiedByName", "ModifiedDate", "NumOfCompetencyForMatching", "YearsOfExperience" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"), true, 3, null, null, new DateTime(2023, 1, 10, 0, 26, 11, 974, DateTimeKind.Local).AddTicks(7448), true, false, false, null, null, null, 3, true });

            migrationBuilder.InsertData(
                table: "SLARequirementsConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "SLARequirementDetails" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"), null, null, new DateTime(2023, 1, 10, 0, 26, 11, 975, DateTimeKind.Local).AddTicks(5778), false, null, null, null, @"[{""activity"":{""id"":""1"",""nameAr"":""Verify vacancy (close if not correct) or publish"",""nameEn"":""Verify vacancy (close if not correct) or publish""},""activityOwner"":{""id"":""1"",""nameAr"":""HR business partner"",""nameEn"":""HR business partner""},""escalTo"":{""id"":""1"",""nameAr"":""To HRBP Director"",""nameEn"":""To HRBP Director""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""2"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""2"",""nameAr"":""Current manager"",""nameEn"":""Current manager""},""escalTo"":{""id"":""2"",""nameAr"":""HRBP + Sourcing & Assessment Director & HRBP"",""nameEn"":""HRBP + Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""3"",""nameAr"":""Review/finalize the ranking"",""nameEn"":""Review/finalize the ranking""},""activityOwner"":{""id"":""3"",""nameAr"":""Current manager"",""nameEn"":""Current manager""},""escalTo"":{""id"":""3"",""nameAr"":""HRBP + Sourcing & Assessment Director & HRBP"",""nameEn"":""HRBP + Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},""activity"":{""id"":""4"",""nameAr"":""Behavioural Assessment"",""nameEn"":""Behavioural Assessment""},""activityOwner"":{""id"":""4"",""nameAr"":""Recruiter/Zatca academy"",""nameEn"":""Recruiter/Zatca academy""},""escalTo"":{""id"":""4"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""5"",""nameAr"":""Interview Process"",""nameEn"":""Interview Process""},""activityOwner"":{""id"":""5"",""nameAr"":""Recruiter"",""nameEn"":""Recruiter""},""escalTo"":{""id"":""5"",""nameAr"":""Sourcing & Assessment Director & HRBP"",""nameEn"":""Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""6"",""nameAr"":""Rank and select profile for approval"",""nameEn"":""Rank and select profile for approval""},""activityOwner"":{""id"":""6"",""nameAr"":""Hiring manager"",""nameEn"":""Hiring manager""},""escalTo"":{""id"":""6"",""nameAr"":""GM of hiring manager & HRBP"",""nameEn"":""GM of hiring manager & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""7"",""nameAr"":""Review request and approval"",""nameEn"":""Review request and approval""},""activityOwner"":{""id"":""7"",""nameAr"":""GM of hiring manager"",""nameEn"":""GM of hiring manager""},""escalTo"":{""id"":""7"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""8"",""nameAr"":""Review request"",""nameEn"":""Review request""},""activityOwner"":{""id"":""8"",""nameAr"":""Deputy governor of hiring manager"",""nameEn"":""Deputy governor of hiring manager""},""escalTo"":{""id"":""8"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""9"",""nameAr"":""Execute the security clearance"",""nameEn"":""Execute the security clearance""},""activityOwner"":{""id"":""9"",""nameAr"":""Security team"",""nameEn"":""Security team""},""escalTo"":{""id"":""9"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""10"",""nameAr"":""Update compensation data"",""nameEn"":""Update compensation data""},""activityOwner"":{""id"":""10"",""nameAr"":""Compensation team"",""nameEn"":""Compensation team""},""escalTo"":{""id"":""10"",""nameAr"":""Compensation director & HRBP"",""nameEn"":""Compensation director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""11"",""nameAr"":""Approval compensation"",""nameEn"":""Approval compensation""},""activityOwner"":{""id"":""11"",""nameAr"":""Compensation manager"",""nameEn"":""Compensation manager""},""escalTo"":{""id"":""11"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""12"",""nameAr"":""Review and approve"",""nameEn"":""Review and approve""},""activityOwner"":{""id"":""12"",""nameAr"":""GM of talent performance"",""nameEn"":""GM of talent performance""},""escalTo"":{""id"":""12"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""13"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""13"",""nameAr"":""Deputy governor-HC"",""nameEn"":""Deputy governor-HC""},""escalTo"":{""id"":""13"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""14"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""14"",""nameAr"":""Governor"",""nameEn"":""Governor""},""escalTo"":{""id"":""14"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""15"",""nameAr"":""Review"",""nameEn"":""Review""},""activityOwner"":{""id"":""15"",""nameAr"":""Deputy governor of hiring anager"",""nameEn"":""Deputy governor of hiring anager""},""escalTo"":{""id"":""15"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""16"",""nameAr"":""Decide for further action"",""nameEn"":""Decide for further action""},""activityOwner"":{""id"":""16"",""nameAr"":""Hiring manager"",""nameEn"":""Hiring manager""},""escalTo"":{""id"":""16"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false}]
" });

            migrationBuilder.InsertData(
                table: "ScoringEngineConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "ScoringEnginConfigDetail" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"), null, null, new DateTime(2023, 1, 10, 0, 26, 11, 971, DateTimeKind.Local).AddTicks(7083), false, null, null, null, "{\"location\":{\"locTypeAValue\":9,\"locTypeBValu\":15,\"locTypeCValue\":25,\"locTypeBValue\":15},\"commitAndDiscipline\":{\"commitAndDisciplineOneValue\":5,\"commitAndDisciplineTwoValue\":10,\"commitAndDisciplineThreeValue\":15},\"durationTheServiceSite\":{\"durationTheServiceSiteLessFiveValue\":10,\"durationTheServiceSiteUpFiveValue\":15,\"durationTheServiceSiteUpEightValue\":20},\"perfomEval\":{\"perfomEvalRateOneValue\":10,\"perfomEvalRateTwoValue\":10,\"perfomEvalRateThreeValue\":20,\"perfomEvalRateFourValue\":30,\"perfomEvalRateFiveValue\":5}}" });

            migrationBuilder.InsertData(
                table: "SmartJobMatchingNotificationsConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "DiwanInbox", "Email", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"), null, null, new DateTime(2023, 1, 10, 0, 26, 11, 975, DateTimeKind.Local).AddTicks(1497), false, true, false, null, null, null });

            migrationBuilder.InsertData(
                table: "TieBreakCriteriaConfigurations",
                columns: new[] { "Id", "AveragePercentagePerformanceLastTwoYear", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "TieBreakCriteriaConfigDetail", "TotalPercentageOfLevelEducation", "TotalPercentageYearOfExperienceInZatca" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"), 40, null, null, new DateTime(2023, 1, 10, 0, 26, 11, 972, DateTimeKind.Local).AddTicks(4158), false, null, null, null, "{\"mainPercentageTieBreakCriteriaConfig\":{\"totalYearsExperience\":30,\"averagePerformanceInTheLastTwoYears\":40,\"levelEducationPercentage\":30},\"levelEducation\":[],\"yearsExperience\":[]}", 30, 30 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"));

            migrationBuilder.DeleteData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"));

            migrationBuilder.DeleteData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"));

            migrationBuilder.DeleteData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"));

            migrationBuilder.DeleteData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f991"));

            migrationBuilder.DeleteData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f981"));

            migrationBuilder.DeleteData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"));

            migrationBuilder.DeleteData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"));

            migrationBuilder.InsertData(
                table: "GeneralSettingsConfigurations",
                columns: new[] { "Id", "AllowedNumOfJobApplication", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "JobVacanciesInCurrnetDept", "MinNumOfCandidates", "ModifiedById", "ModifiedByName", "ModifiedDate", "NumOfActiveApplicationAtTime" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"), 3, null, null, new DateTime(2023, 1, 10, 0, 21, 56, 100, DateTimeKind.Local).AddTicks(9860), false, 15, 3, null, null, null, 3 });

            migrationBuilder.InsertData(
                table: "InterviewAssessmentWeightageConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "EvaluationsTechnicalAndBehavioral", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "PersonalInterviews" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f980"), null, null, new DateTime(2023, 1, 10, 0, 21, 56, 100, DateTimeKind.Local).AddTicks(5327), 30, false, null, null, null, 70 });

            migrationBuilder.InsertData(
                table: "InterviewEvaluationTemplateConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "InterviewTempDetails", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f983"), null, null, new DateTime(2023, 1, 10, 0, 21, 56, 101, DateTimeKind.Local).AddTicks(3329), "[{\"number\":1,\"points \":0,\"question\":\"\",\"technical\":false}]", false, null, null, null });

            migrationBuilder.InsertData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                columns: new[] { "Id", "Competency", "CompetencyMatchPercentage", "CreatedById", "CreatedByName", "CreatedDate", "Education", "IsDeleted", "JobFamily", "ModifiedById", "ModifiedByName", "ModifiedDate", "NumOfCompetencyForMatching", "YearsOfExperience" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f987"), true, 3, null, null, new DateTime(2023, 1, 10, 0, 21, 56, 101, DateTimeKind.Local).AddTicks(8328), true, false, false, null, null, null, 3, true });

            migrationBuilder.InsertData(
                table: "SLARequirementsConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "SLARequirementDetails" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f998"), null, null, new DateTime(2023, 1, 10, 0, 21, 56, 102, DateTimeKind.Local).AddTicks(6119), false, null, null, null, @"[{""activity"":{""id"":""1"",""nameAr"":""Verify vacancy (close if not correct) or publish"",""nameEn"":""Verify vacancy (close if not correct) or publish""},""activityOwner"":{""id"":""1"",""nameAr"":""HR business partner"",""nameEn"":""HR business partner""},""escalTo"":{""id"":""1"",""nameAr"":""To HRBP Director"",""nameEn"":""To HRBP Director""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""2"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""2"",""nameAr"":""Current manager"",""nameEn"":""Current manager""},""escalTo"":{""id"":""2"",""nameAr"":""HRBP + Sourcing & Assessment Director & HRBP"",""nameEn"":""HRBP + Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""3"",""nameAr"":""Review/finalize the ranking"",""nameEn"":""Review/finalize the ranking""},""activityOwner"":{""id"":""3"",""nameAr"":""Current manager"",""nameEn"":""Current manager""},""escalTo"":{""id"":""3"",""nameAr"":""HRBP + Sourcing & Assessment Director & HRBP"",""nameEn"":""HRBP + Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},""activity"":{""id"":""4"",""nameAr"":""Behavioural Assessment"",""nameEn"":""Behavioural Assessment""},""activityOwner"":{""id"":""4"",""nameAr"":""Recruiter/Zatca academy"",""nameEn"":""Recruiter/Zatca academy""},""escalTo"":{""id"":""4"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""5"",""nameAr"":""Interview Process"",""nameEn"":""Interview Process""},""activityOwner"":{""id"":""5"",""nameAr"":""Recruiter"",""nameEn"":""Recruiter""},""escalTo"":{""id"":""5"",""nameAr"":""Sourcing & Assessment Director & HRBP"",""nameEn"":""Sourcing & Assessment Director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""6"",""nameAr"":""Rank and select profile for approval"",""nameEn"":""Rank and select profile for approval""},""activityOwner"":{""id"":""6"",""nameAr"":""Hiring manager"",""nameEn"":""Hiring manager""},""escalTo"":{""id"":""6"",""nameAr"":""GM of hiring manager & HRBP"",""nameEn"":""GM of hiring manager & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""7"",""nameAr"":""Review request and approval"",""nameEn"":""Review request and approval""},""activityOwner"":{""id"":""7"",""nameAr"":""GM of hiring manager"",""nameEn"":""GM of hiring manager""},""escalTo"":{""id"":""7"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""8"",""nameAr"":""Review request"",""nameEn"":""Review request""},""activityOwner"":{""id"":""8"",""nameAr"":""Deputy governor of hiring manager"",""nameEn"":""Deputy governor of hiring manager""},""escalTo"":{""id"":""8"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""9"",""nameAr"":""Execute the security clearance"",""nameEn"":""Execute the security clearance""},""activityOwner"":{""id"":""9"",""nameAr"":""Security team"",""nameEn"":""Security team""},""escalTo"":{""id"":""9"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""10"",""nameAr"":""Update compensation data"",""nameEn"":""Update compensation data""},""activityOwner"":{""id"":""10"",""nameAr"":""Compensation team"",""nameEn"":""Compensation team""},""escalTo"":{""id"":""10"",""nameAr"":""Compensation director & HRBP"",""nameEn"":""Compensation director & HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""11"",""nameAr"":""Approval compensation"",""nameEn"":""Approval compensation""},""activityOwner"":{""id"":""11"",""nameAr"":""Compensation manager"",""nameEn"":""Compensation manager""},""escalTo"":{""id"":""11"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""12"",""nameAr"":""Review and approve"",""nameEn"":""Review and approve""},""activityOwner"":{""id"":""12"",""nameAr"":""GM of talent performance"",""nameEn"":""GM of talent performance""},""escalTo"":{""id"":""12"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""13"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""13"",""nameAr"":""Deputy governor-HC"",""nameEn"":""Deputy governor-HC""},""escalTo"":{""id"":""13"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""14"",""nameAr"":""Approval"",""nameEn"":""Approval""},""activityOwner"":{""id"":""14"",""nameAr"":""Governor"",""nameEn"":""Governor""},""escalTo"":{""id"":""14"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""15"",""nameAr"":""Review"",""nameEn"":""Review""},""activityOwner"":{""id"":""15"",""nameAr"":""Deputy governor of hiring anager"",""nameEn"":""Deputy governor of hiring anager""},""escalTo"":{""id"":""15"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false},{""activity"":{""id"":""16"",""nameAr"":""Decide for further action"",""nameEn"":""Decide for further action""},""activityOwner"":{""id"":""16"",""nameAr"":""Hiring manager"",""nameEn"":""Hiring manager""},""escalTo"":{""id"":""16"",""nameAr"":""HRBP"",""nameEn"":""HRBP""},""timeInWorkDay"":0,""isActive"":false}]
" });

            migrationBuilder.InsertData(
                table: "ScoringEngineConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "ScoringEnginConfigDetail" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"), null, null, new DateTime(2023, 1, 10, 0, 21, 56, 99, DateTimeKind.Local).AddTicks(6965), false, null, null, null, "{\"location\":{\"locTypeAValue\":9,\"locTypeBValu\":15,\"locTypeCValue\":25,\"locTypeBValue\":15},\"commitAndDiscipline\":{\"commitAndDisciplineOneValue\":5,\"commitAndDisciplineTwoValue\":10,\"commitAndDisciplineThreeValue\":15},\"durationTheServiceSite\":{\"durationTheServiceSiteLessFiveValue\":10,\"durationTheServiceSiteUpFiveValue\":15,\"durationTheServiceSiteUpEightValue\":20},\"perfomEval\":{\"perfomEvalRateOneValue\":10,\"perfomEvalRateTwoValue\":10,\"perfomEvalRateThreeValue\":20,\"perfomEvalRateFourValue\":30,\"perfomEvalRateFiveValue\":5}}" });

            migrationBuilder.InsertData(
                table: "SmartJobMatchingNotificationsConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "DiwanInbox", "Email", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f997"), null, null, new DateTime(2023, 1, 10, 0, 21, 56, 102, DateTimeKind.Local).AddTicks(2213), false, true, false, null, null, null });

            migrationBuilder.InsertData(
                table: "TieBreakCriteriaConfigurations",
                columns: new[] { "Id", "AveragePercentagePerformanceLastTwoYear", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "TieBreakCriteriaConfigDetail", "TotalPercentageOfLevelEducation", "TotalPercentageYearOfExperienceInZatca" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f889"), 40, null, null, new DateTime(2023, 1, 10, 0, 21, 56, 100, DateTimeKind.Local).AddTicks(1707), false, null, null, null, "{\"mainPercentageTieBreakCriteriaConfig\":{\"totalYearsExperience\":30,\"averagePerformanceInTheLastTwoYears\":40,\"levelEducationPercentage\":30},\"levelEducation\":[],\"yearsExperience\":[]}", 30, 30 });
        }
    }
}
