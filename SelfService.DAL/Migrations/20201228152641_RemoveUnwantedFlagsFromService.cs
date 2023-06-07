using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveUnwantedFlagsFromService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestsHistoryMobileVisibilityAndroid",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "RequestsHistoryMobileVisibilityIos",
                table: "Services");

            migrationBuilder.AddColumn<bool>(
                name: "RequestSubmissionMobileVisibilityAndroid",
                table: "Services",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequestSubmissionMobileVisibilityIos",
                table: "Services",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestSubmissionMobileVisibilityAndroid",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "RequestSubmissionMobileVisibilityIos",
                table: "Services");

            migrationBuilder.AddColumn<bool>(
                name: "RequestsHistoryMobileVisibilityAndroid",
                table: "Services",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequestsHistoryMobileVisibilityIos",
                table: "Services",
                type: "bit",
                nullable: true);
        }
    }
}
