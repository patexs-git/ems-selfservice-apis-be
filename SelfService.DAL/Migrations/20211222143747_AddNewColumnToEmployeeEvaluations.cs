using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewColumnToEmployeeEvaluations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Evaluation",
                table: "EmployeeEvaluations");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "EmployeeEvaluations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Rating",
                table: "EmployeeEvaluations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemplateName",
                table: "EmployeeEvaluations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "EmployeeEvaluations");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "EmployeeEvaluations");

            migrationBuilder.DropColumn(
                name: "TemplateName",
                table: "EmployeeEvaluations");

            migrationBuilder.AddColumn<string>(
                name: "Evaluation",
                table: "EmployeeEvaluations",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
