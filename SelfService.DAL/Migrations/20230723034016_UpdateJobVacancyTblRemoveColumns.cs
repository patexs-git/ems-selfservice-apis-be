using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateJobVacancyTblRemoveColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobTitleCode",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "JobVacancy");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JobTitleCode",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
