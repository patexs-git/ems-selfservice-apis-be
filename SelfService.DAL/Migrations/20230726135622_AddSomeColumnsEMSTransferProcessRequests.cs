using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSomeColumnsEMSTransferProcessRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartment",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDivision",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentGeneralDepartment",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentJobCode",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLineManager",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocation",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSection",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSector",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentUnit",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeName",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EnrollDate",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerAction",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FutureManagerActionDate",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerNote",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Justification",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequesterManagerAction",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RequesterManagerActionDate",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequesterManagerNote",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondManagerAction",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SecondManagerActionDate",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondManagerNote",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDepartment",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDivision",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingGeneralDepartment",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSection",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSector",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingUnit",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentDepartment",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDivision",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentGeneralDepartment",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentJobCode",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLineManager",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLocation",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSection",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSector",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentUnit",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "EmployeeName",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "EnrollDate",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureManagerAction",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureManagerActionDate",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureManagerNote",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "Justification",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequesterManagerAction",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequesterManagerActionDate",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequesterManagerNote",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SecondManagerAction",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SecondManagerActionDate",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SecondManagerNote",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDepartment",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDivision",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingGeneralDepartment",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSection",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSector",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingUnit",
                table: "EMSTransferProcesRequestsDashboards");
        }
    }
}
