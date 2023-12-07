using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSAddTwoColumnsInPlanPreparation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "EMSRotationPlanPreparations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "EMSRotationPlanPreparations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RotationPlanPreparationConfig",
                table: "EMSRotationPlanPreparations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "EMSRotationPlanPreparations");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "EMSRotationPlanPreparations");

            migrationBuilder.DropColumn(
                name: "RotationPlanPreparationConfig",
                table: "EMSRotationPlanPreparations");
        }
    }
}
