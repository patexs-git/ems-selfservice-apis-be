using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSlaStatusToJobApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SlaStatusAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlaStatusCode",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlaStatusEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SlaStatusId",
                table: "JobApplication",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SlaStatusAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SlaStatusCode",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SlaStatusEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SlaStatusId",
                table: "JobApplication");
        }
    }
}
