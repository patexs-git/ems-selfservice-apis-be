using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddEmployeeNameEnAndArToJobApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeName",
                table: "JobApplication");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNameAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNameEn",
                table: "JobApplication",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeNameAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "EmployeeNameEn",
                table: "JobApplication");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeName",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
