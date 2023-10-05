using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateJobVacancyProperities3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalYearsOfExperince",
                table: "JobVacancy");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalYearsOfExperience",
                table: "JobVacancy",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalYearsOfExperience",
                table: "JobVacancy");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalYearsOfExperince",
                table: "JobVacancy",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
