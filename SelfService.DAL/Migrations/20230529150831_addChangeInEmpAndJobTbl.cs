using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addChangeInEmpAndJobTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobTitleAr",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobTitleCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "JobTitleEn",
                table: "EmployeeProfile");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfRelease_More",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentType",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionType",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FTE2_More",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentType",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobFamily3_More",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleClassification",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdate_More",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RemarkComment_More",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionType",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorType",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitType",
                table: "JobVacancy",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfRelease_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DepartmentType",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionType",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "FTE2_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentType",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobFamily3_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobTitleClassification",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "LastUpdate_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "RemarkComment_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectionType",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectorType",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "UnitType",
                table: "JobVacancy");

            migrationBuilder.AddColumn<string>(
                name: "JobTitleAr",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleCode",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleEn",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
