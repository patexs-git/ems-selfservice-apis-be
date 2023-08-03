using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddColumnsPLRTempAssignments : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PendingOnRoleAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PendingOnRoleEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "statusAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "statusEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PendingOnRoleAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "PendingOnRoleEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "statusAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "statusEn",
                table: "EMSTempAssignmentRequestsDashboards");
        }
    }
}
