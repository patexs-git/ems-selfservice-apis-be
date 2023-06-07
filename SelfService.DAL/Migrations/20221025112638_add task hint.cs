using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addtaskhint : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HintAr",
                table: "Tasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HintEn",
                table: "Tasks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HintAr",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "HintEn",
                table: "Tasks");
        }
    }
}
