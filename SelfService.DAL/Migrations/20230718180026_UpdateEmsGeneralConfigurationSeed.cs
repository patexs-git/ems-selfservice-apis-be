using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateEmsGeneralConfigurationSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EMSGeneralConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("795753f0-7909-452b-af93-9be9e411c308"),
                columns: new[] { "MaxPercentagePerDept", "MinGrade" },
                values: new object[] { 15, 3 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EMSGeneralConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("795753f0-7909-452b-af93-9be9e411c308"),
                columns: new[] { "MaxPercentagePerDept", "MinGrade" },
                values: new object[] { 3, 15 });
        }
    }
}
