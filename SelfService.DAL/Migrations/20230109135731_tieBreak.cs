using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class tieBreak : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f982"));

            migrationBuilder.InsertData(
                table: "ScoringEngineConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "ScoringEnginConfigDetail" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"), null, null, new DateTime(2023, 1, 9, 15, 57, 31, 184, DateTimeKind.Local).AddTicks(6159), false, null, null, null, @"""{
""location"":{
""locTypeAValue"":6,
""locTypeBValue"":6,
""locTypeCValue"":6
},
""commitAndDiscipline"":{
""commitAndDisciplineOneValue"":10,
""commitAndDisciplineTwoValue"":20,
""commitAndDisciplineThreeValue"":30
},
""durationTheServiceSite"":{
""durationTheServiceSiteLessFiveValue"":20,
""durationTheServiceSiteUpFiveValue"":25,
""durationTheServiceSiteUpEightValue"":30
},
""perfomEval"":{
""perfomEvalRateOneValue"":5,
""perfomEvalRateTwoValue"":10,
""perfomEvalRateThreeValue"":15,
""perfomEvalRateFourValue"":20,
""perfomEvalRateFiveValue"":25}
}""
" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"));

            migrationBuilder.InsertData(
                table: "ScoringEngineConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "ScoringEnginConfigDetail" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f982"), null, null, new DateTime(2023, 1, 9, 14, 34, 9, 33, DateTimeKind.Local).AddTicks(2141), false, null, null, null, @"""{
""location"":{
""locTypeAValue"":6,
""locTypeBValue"":6,
""locTypeCValue"":6
},
""commitAndDiscipline"":{
""commitAndDisciplineOneValue"":10,
""commitAndDisciplineTwoValue"":20,
""commitAndDisciplineThreeValue"":30
},
""durationTheServiceSite"":{
""durationTheServiceSiteLessFiveValue"":20,
""durationTheServiceSiteUpFiveValue"":25,
""durationTheServiceSiteUpEightValue"":30
},
""perfomEval"":{
""perfomEvalRateOneValue"":5,
""perfomEvalRateTwoValue"":10,
""perfomEvalRateThreeValue"":15,
""perfomEvalRateFourValue"":20,
""perfomEvalRateFiveValue"":25}
}""
" });
        }
    }
}
