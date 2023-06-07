using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddManagerAr_En_EmailInJobApp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ManagerEmail",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerNameAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerNameEn",
                table: "JobApplication",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManagerEmail",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "ManagerNameAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "ManagerNameEn",
                table: "JobApplication");
        }
    }
}
