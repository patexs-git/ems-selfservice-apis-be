using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EmsAddViolationTypeInEmsMobilityEngineViolation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "ViolationDate",
                table: "EMSMobilityEngineViolations",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "ViolationType",
                table: "EMSMobilityEngineViolations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ViolationType",
                table: "EMSMobilityEngineViolations");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ViolationDate",
                table: "EMSMobilityEngineViolations",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);
        }
    }
}
