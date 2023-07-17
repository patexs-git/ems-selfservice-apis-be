using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatEmployeeProfileToDeleteColum : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "DevisionId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "DevisionIdAR",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "DevisionIdEN",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "EducationLevelId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "EducationNameAR",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "EducationNameEN",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobGrade",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobTitleId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobfamilyId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "NationalityId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "EmployeeProfile");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "EmployeeProfile",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DevisionId",
                table: "EmployeeProfile",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionIdAR",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionIdEN",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EducationLevelId",
                table: "EmployeeProfile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EducationNameAR",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EducationNameEN",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GeneralDepartmentId",
                table: "EmployeeProfile",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobGrade",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleId",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobfamilyId",
                table: "EmployeeProfile",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationId",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalityId",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectionId",
                table: "EmployeeProfile",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectorId",
                table: "EmployeeProfile",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "EmployeeProfile",
                type: "int",
                nullable: true);
        }
    }
}
