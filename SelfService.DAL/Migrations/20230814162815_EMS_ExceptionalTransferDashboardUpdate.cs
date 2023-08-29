using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMS_ExceptionalTransferDashboardUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestDate",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.AlterColumn<int>(
                name: "statusId",
                table: "EMSExceptionTransferRequestsDashboards",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "GradeAr",
                table: "EMSExceptionTransferRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GradeEn",
                table: "EMSExceptionTransferRequestsDashboards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GradeAr",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "GradeEn",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.AlterColumn<int>(
                name: "statusId",
                table: "EMSExceptionTransferRequestsDashboards",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RequestDate",
                table: "EMSExceptionTransferRequestsDashboards",
                type: "datetime2",
                nullable: true);
        }
    }
}
