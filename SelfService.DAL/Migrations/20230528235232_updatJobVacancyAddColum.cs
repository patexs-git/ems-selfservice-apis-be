using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatJobVacancyAddColum : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DepartmentCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionAR",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionEN",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Educations",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeclassCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeclassDesc",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FTE",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HRBCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HRBFullNameAr",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HRBFullNameEn",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HiringMangerCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HiringMangerFullNameAr",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HiringMangerFullNameEn",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobfamilyCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "MaximumSalary",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "MinimumSalary",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayGradCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlaStatusCode",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitCode",
                table: "JobVacancy",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Educations",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EmployeeclassCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EmployeeclassDesc",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "FTE",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "HRBCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "HRBFullNameAr",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "HRBFullNameEn",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "HiringMangerCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "HiringMangerFullNameAr",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "HiringMangerFullNameEn",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobTitleCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobfamilyCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "LocationCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "MaximumSalary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "MinimumSalary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "PayGradCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectionCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectorCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SlaStatusCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "UnitCode",
                table: "JobVacancy");
        }
    }
}
