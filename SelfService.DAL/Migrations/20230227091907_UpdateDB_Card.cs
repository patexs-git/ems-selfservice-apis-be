using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateDB_Card : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ClosingDate",
                table: "JobVacancy",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "RecruiterNameAr",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecruiterNameEn",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousLocationAR",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousLocationEN",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousPositionAR",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousPositionEN",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousSectorAR",
                table: "EmployeeProfile",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousSectorEN",
                table: "EmployeeProfile",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClosingDate",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "RecruiterNameAr",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "RecruiterNameEn",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "PreviousLocationAR",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PreviousLocationEN",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PreviousPositionAR",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PreviousPositionEN",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PreviousSectorAR",
                table: "EmployeeProfile");

            migrationBuilder.DropColumn(
                name: "PreviousSectorEN",
                table: "EmployeeProfile");
        }
    }
}
