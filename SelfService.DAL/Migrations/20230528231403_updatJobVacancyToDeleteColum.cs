using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatJobVacancyToDeleteColum : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionIdAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionIdEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EducationLevelId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EducationNameAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EducationNameEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Employeeclass",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "FTE",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobTitleId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobfamilyId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Maxsalary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Minsalary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SlaStatusId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "JobVacancy");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DevisionId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionIdAR",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionIdEN",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EducationLevelId",
                table: "JobVacancy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EducationNameAR",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EducationNameEN",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Employeeclass",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FTE",
                table: "JobVacancy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GeneralDepartmentId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Grade",
                table: "JobVacancy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "JobTitleId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobfamilyId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Maxsalary",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Minsalary",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectionId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectorId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SlaStatusId",
                table: "JobVacancy",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "JobVacancy",
                type: "int",
                nullable: true);
        }
    }
}
