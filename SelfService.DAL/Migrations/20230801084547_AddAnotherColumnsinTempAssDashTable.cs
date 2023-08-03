using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddAnotherColumnsinTempAssDashTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GradeAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GradeEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorId",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingLocation",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GradeAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "GradeEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SectorAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SectorEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingLocation",
                table: "EMSTempAssignmentRequestsDashboards");
        }
    }
}
