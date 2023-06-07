using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addcolumnstoTRcoursetrainingrequesttable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "TR_CourseTrainingBudgets");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "TR_CourseTrainingBudgets",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "RequestOrder",
                table: "TR_CourseTrainingBudgets",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "TR_CourseTrainingBudgets",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "TR_CourseTrainingBudgets",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "TR_CourseTrainingBudgets");

            migrationBuilder.DropColumn(
                name: "RequestOrder",
                table: "TR_CourseTrainingBudgets");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TR_CourseTrainingBudgets");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TR_CourseTrainingBudgets");

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                table: "TR_CourseTrainingBudgets",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
