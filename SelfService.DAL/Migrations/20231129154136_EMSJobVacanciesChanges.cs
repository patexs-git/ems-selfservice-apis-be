using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSJobVacanciesChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CostcentreNameAr",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostcentreNameEn",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EffectiveStatus",
                table: "JobVacancy",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HireLevelPositionAr",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HireLevelPositionEn",
                table: "JobVacancy",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostcentreNameAr",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "CostcentreNameEn",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EffectiveStatus",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "HireLevelPositionAr",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "HireLevelPositionEn",
                table: "JobVacancy");
        }
    }
}
