using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class DeleteDateFromTblForChangeType6Jun : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<int>(
                name: "Yearsofexperience",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "ToBeRecruited",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Yearsofexperience",
                table: "JobVacancy",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "ToBeRecruited",
                table: "JobVacancy",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Assessment",
                table: "JobVacancy",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BudgetedPosition",
                table: "JobVacancy",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClosingDate",
                table: "JobVacancy",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CriticalityScore",
                table: "JobVacancy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfRelease_More",
                table: "JobVacancy",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDatePosting",
                table: "JobVacancy",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Interview",
                table: "JobVacancy",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdate_More",
                table: "JobVacancy",
                type: "datetime2",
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

            migrationBuilder.AddColumn<bool>(
                name: "MultipleIncumbentAllowed",
                table: "JobVacancy",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RegularOrTemporary",
                table: "JobVacancy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StandardWeeklyHours",
                table: "JobVacancy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "JobVacancy",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDatePosting",
                table: "JobVacancy",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderCode",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HiringDate",
                table: "EmployeeProfile",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "PositionStartDate",
                table: "EmployeeProfile",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Yearsofexperience",
                table: "EmployeeProfile",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
