using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRotationCompensationProps : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "NumberOfEmployees",
                table: "EMSRotationRequests",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(20,0)");

            migrationBuilder.AddColumn<string>(
                name: "Errors",
                table: "EMSRotationRequests",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "EMSRotationRequests",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CurrentCompensationData",
                table: "EMSRotationCandidates",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "CurrentTotalSalary",
                table: "EMSRotationCandidates",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "AutoCompensationData",
                table: "EMSRotationCandidateDestinations",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "FutureTotalSalary",
                table: "EMSRotationCandidateDestinations",
                nullable: false,
                defaultValue: 0f);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Errors",
                table: "EMSRotationRequests");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "EMSRotationRequests");

            migrationBuilder.DropColumn(
                name: "CurrentCompensationData",
                table: "EMSRotationCandidates");

            migrationBuilder.DropColumn(
                name: "CurrentTotalSalary",
                table: "EMSRotationCandidates");

            migrationBuilder.DropColumn(
                name: "AutoCompensationData",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "FutureTotalSalary",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.AlterColumn<decimal>(
                name: "NumberOfEmployees",
                table: "EMSRotationRequests",
                type: "decimal(20,0)",
                nullable: false,
                oldClrType: typeof(int));
        }
    }
}
