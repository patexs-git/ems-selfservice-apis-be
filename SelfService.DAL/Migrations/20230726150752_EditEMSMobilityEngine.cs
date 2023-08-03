using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EditEMSMobilityEngine : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EMSMobEngineConfigDetail",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EMSMobEngineConfigDetail",
                table: "EMSMobilityEngineConfigurations");
        }
    }
}
