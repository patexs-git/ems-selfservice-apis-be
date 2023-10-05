using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveJobVacancyNotRequiredProperities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeclassDesc",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "FTE2_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobFamily3_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobRequisition",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "MaximumSalary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "MinimumSalary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Yearsofexperience",
                table: "JobVacancy");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmployeeclassDesc",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FTE2_More",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobFamily3_More",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobRequisition",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "MaximumSalary",
                table: "JobVacancy",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "MinimumSalary",
                table: "JobVacancy",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Yearsofexperience",
                table: "JobVacancy",
                type: "int",
                nullable: true);
        }
    }
}
