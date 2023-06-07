using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Excel_Colum : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContractType",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobDegree",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobNumber",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResidenceNumber",
                table: "AdminDashboardRequest",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContractType",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "JobDegree",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "JobNumber",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "ResidenceNumber",
                table: "AdminDashboardRequest");
        }
    }
}
