using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSecurityFormAndIsClearInJobApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsClear",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecurityForm",
                table: "JobApplication",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsClear",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SecurityForm",
                table: "JobApplication");
        }
    }
}
