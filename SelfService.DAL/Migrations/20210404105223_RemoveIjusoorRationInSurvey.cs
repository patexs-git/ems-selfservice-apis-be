using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveIjusoorRationInSurvey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IjussorSurveyValue",
                table: "Surveys");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "IjussorSurveyValue",
                table: "Surveys",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
