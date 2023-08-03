using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateCompensationConfigurations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Detials",
                table: "CompensationConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "CompensationConfigurations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Detials",
                table: "CompensationConfigurations");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "CompensationConfigurations");
        }
    }
}
