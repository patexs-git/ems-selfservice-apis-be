using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddUserIdForTaskAndRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TaskOnUserId",
                table: "Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedForUserId",
                table: "Requests",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaskOnUserId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "CreatedForUserId",
                table: "Requests");
        }
    }
}
