using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class tieBreakedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 9, 16, 1, 34, 855, DateTimeKind.Local).AddTicks(2173));

            migrationBuilder.InsertData(
                table: "TieBreakCriteriaConfigurations",
                columns: new[] { "Id", "AveragePercentagePerformanceLastTwoYear", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate", "TieBreakCriteriaConfigDetail", "TotalPercentageOfLevelEducation", "TotalPercentageYearOfExperienceInZatca" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"), 0, null, null, new DateTime(2023, 1, 9, 16, 1, 34, 855, DateTimeKind.Local).AddTicks(7516), false, null, null, null, "{\"mainPercentageTieBreakCriteriaConfig\":{\"totalYearsExperience\":0,\"averagePerformanceInTheLastTwoYears\":0,\"levelEducationPercentage\":0},\"levelEducation\":[],\"yearsExperience\":[]}", 0, 0 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 9, 15, 57, 31, 184, DateTimeKind.Local).AddTicks(6159));
        }
    }
}
