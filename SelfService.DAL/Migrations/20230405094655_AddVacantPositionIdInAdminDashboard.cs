using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddVacantPositionIdInAdminDashboard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VacantPositionId",
                table: "AdminDashboardRequest",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VacantPositionId",
                table: "AdminDashboardRequest");
        }
    }
}
