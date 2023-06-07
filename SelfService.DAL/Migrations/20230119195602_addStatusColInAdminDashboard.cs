using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addStatusColInAdminDashboard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MedicalRiskStatus",
                table: "AdminDashboardRequest");

            migrationBuilder.AddColumn<string>(
                name: "MedicalRiskStatusCode",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedicalRiskStatusName",
                table: "AdminDashboardRequest",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MedicalRiskStatusCode",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "MedicalRiskStatusName",
                table: "AdminDashboardRequest");

            migrationBuilder.AddColumn<string>(
                name: "MedicalRiskStatus",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
