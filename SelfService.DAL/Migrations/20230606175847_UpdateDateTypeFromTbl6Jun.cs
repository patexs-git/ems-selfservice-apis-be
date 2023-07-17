using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateDateTypeFromTbl6Jun : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Assessment",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BudgetedPosition",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClosingDate",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CriticalityScore",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfRelease_More",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffictiveDate",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDatePosting",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Interview",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdate_More",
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

            migrationBuilder.AddColumn<bool>(
                name: "MultipleIncumbentAllowed",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegularOrTemporary",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StandardWeeklyHours",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDatePosting",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GenderCode",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HiringDate",
                table: "EmployeeProfile",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "PositionStartDate",
                table: "EmployeeProfile",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Yearsofexperience",
                table: "EmployeeProfile",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Assessment",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "BudgetedPosition",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "ClosingDate",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "CriticalityScore",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DateOfRelease_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EffictiveDate",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EndDatePosting",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Interview",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "LastUpdate_More",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "MaximumSalary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "MinimumSalary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "MultipleIncumbentAllowed",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "RegularOrTemporary",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "StandardWeeklyHours",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "StartDatePosting",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GenderCode",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "HiringDate",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PositionStartDate",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "Yearsofexperience",
                table: "EmployeeProfile");
        }
    }
}
