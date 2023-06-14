using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatEmployeeProfileToAddColums : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DepartmentCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionAR",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionEN",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Educations",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobfamilyCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerEmail",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalityCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayGradeAr",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayGradeCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayGradeEn",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionNameAr",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionNameEn",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PositionStartDate",
                table: "EmployeeProfile",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SectionCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitCode",
                table: "EmployeeProfile",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "DevisionAR",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "DevisionCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "DevisionEN",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "Educations",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "GenderCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobTitleCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobfamilyCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "LocationCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "ManagerCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "ManagerEmail",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "NationalityCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PayGradeAr",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PayGradeCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PayGradeEn",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PositionCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PositionNameAr",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PositionNameEn",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PositionStartDate",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "SectionCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "SectorCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "UnitCode",
                table: "EmployeeProfile");
        }
    }
}
