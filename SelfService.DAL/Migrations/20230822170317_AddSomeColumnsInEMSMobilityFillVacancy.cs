using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSomeColumnsInEMSMobilityFillVacancy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeGrade",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeLocationAR",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeLocationCode",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeLocationEN",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeSectorAR",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeSectorEN",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeSectorId",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "EMSMobilityFillVacancies",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMSMobilityFillVacancies_RequestId",
                table: "EMSMobilityFillVacancies",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_EMSMobilityFillVacancies_Requests_RequestId",
                table: "EMSMobilityFillVacancies",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSMobilityFillVacancies_Requests_RequestId",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropIndex(
                name: "IX_EMSMobilityFillVacancies_RequestId",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeGrade",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeLocationAR",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeLocationCode",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeLocationEN",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeSectorAR",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeSectorEN",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "EmployeeSectorId",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "EMSMobilityFillVacancies");
        }
    }
}
