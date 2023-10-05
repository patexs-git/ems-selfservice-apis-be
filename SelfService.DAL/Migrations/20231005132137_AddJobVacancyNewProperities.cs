using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddJobVacancyNewProperities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmployeeclassDescAr",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeclassDescEn",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionNameAr",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionNameEn",
                table: "JobVacancy",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeclassDescAr",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EmployeeclassDescEn",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "PositionNameAr",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "PositionNameEn",
                table: "JobVacancy");
        }
    }
}
