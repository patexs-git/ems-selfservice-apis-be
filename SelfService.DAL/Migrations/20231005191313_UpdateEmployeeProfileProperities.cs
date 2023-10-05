using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateEmployeeProfileProperities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Yearsofexperience",
                table: "EmployeeProfile");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalYearsOfExperience",
                table: "EmployeeProfile",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalYearsOfExperience",
                table: "EmployeeProfile");

            migrationBuilder.AddColumn<int>(
                name: "Yearsofexperience",
                table: "EmployeeProfile",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
