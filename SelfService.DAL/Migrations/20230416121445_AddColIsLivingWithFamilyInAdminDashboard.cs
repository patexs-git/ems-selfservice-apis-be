using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddColIsLivingWithFamilyInAdminDashboard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLivingWithFamilyInCurrentLocation",
                table: "AdminDashboardRequest",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLivingWithFamilyInCurrentLocation",
                table: "AdminDashboardRequest");
        }
    }
}
