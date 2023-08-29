using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSFillVacancyUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TopRanked",
                table: "EMSMobilityFillVacancyCandidates");

            migrationBuilder.AddColumn<int>(
                name: "Rank",
                table: "EMSMobilityFillVacancyCandidates",
                nullable: true);

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("ea094b94-d446-41fd-84ba-a5c9512104d1"), "نائب/ وكيل المحافظ للقطاع", "Deputy Governor of Business Unit", "EMSDeputyViceGovernerBusiness" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ea094b94-d446-41fd-84ba-a5c9512104d1"));

            migrationBuilder.DropColumn(
                name: "Rank",
                table: "EMSMobilityFillVacancyCandidates");

            migrationBuilder.AddColumn<bool>(
                name: "TopRanked",
                table: "EMSMobilityFillVacancyCandidates",
                type: "bit",
                nullable: true);
        }
    }
}
