using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateTblJobApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CurrentTaskAssigneeNameAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentTaskAssigneeNameEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentTaskAssigneeUserId",
                table: "JobApplication",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentTaskAssigneeNameAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "CurrentTaskAssigneeNameEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "CurrentTaskAssigneeUserId",
                table: "JobApplication");
        }
    }
}
