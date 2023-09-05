using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewColumnsForRotationPlanTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "EMSRotationFlows",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasFinanicalImpact",
                table: "EMSRotationFlows",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Grade",
                table: "EMSRotationFlows");

            migrationBuilder.DropColumn(
                name: "HasFinanicalImpact",
                table: "EMSRotationFlows");
        }
    }
}
