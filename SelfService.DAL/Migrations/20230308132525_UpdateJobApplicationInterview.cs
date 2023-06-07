using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateJobApplicationInterview : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TimeInterview",
                table: "JobApplicationInterview");

            migrationBuilder.DropColumn(
                name: "UploadLink",
                table: "JobApplicationInterview");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "JobApplicationInterview",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "FromTime",
                table: "JobApplicationInterview",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "ToTime",
                table: "JobApplicationInterview",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<string>(
                name: "WebexLink",
                table: "JobApplicationInterview",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "JobApplicationInterview");

            migrationBuilder.DropColumn(
                name: "FromTime",
                table: "JobApplicationInterview");

            migrationBuilder.DropColumn(
                name: "ToTime",
                table: "JobApplicationInterview");

            migrationBuilder.DropColumn(
                name: "WebexLink",
                table: "JobApplicationInterview");

            migrationBuilder.AddColumn<DateTime>(
                name: "TimeInterview",
                table: "JobApplicationInterview",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "UploadLink",
                table: "JobApplicationInterview",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
