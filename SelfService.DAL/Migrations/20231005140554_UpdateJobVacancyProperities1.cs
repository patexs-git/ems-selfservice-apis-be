using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateJobVacancyProperities1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Hirelevelposition",
                table: "JobVacancy",
                newName: "HireLevelPosition");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HireLevelPosition",
                table: "JobVacancy",
                newName: "Hirelevelposition");
        }
    }
}
