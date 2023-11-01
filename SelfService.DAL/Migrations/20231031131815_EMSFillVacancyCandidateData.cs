using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSFillVacancyCandidateData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoryAr",
                table: "EMSMobilityFillVacancyCandidates",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategoryEn",
                table: "EMSMobilityFillVacancyCandidates",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatusAr",
                table: "EMSMobilityFillVacancyCandidates",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatusEn",
                table: "EMSMobilityFillVacancyCandidates",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryAr",
                table: "EMSMobilityFillVacancyCandidates");

            migrationBuilder.DropColumn(
                name: "CategoryEn",
                table: "EMSMobilityFillVacancyCandidates");

            migrationBuilder.DropColumn(
                name: "MaritalStatusAr",
                table: "EMSMobilityFillVacancyCandidates");

            migrationBuilder.DropColumn(
                name: "MaritalStatusEn",
                table: "EMSMobilityFillVacancyCandidates");
        }
    }
}
