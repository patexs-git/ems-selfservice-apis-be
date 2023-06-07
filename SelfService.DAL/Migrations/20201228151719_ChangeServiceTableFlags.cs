using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeServiceTableFlags : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NotEngineService",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "RequestSubmissionMobileVisibilityAndroid",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "RequestSubmissionMobileVisibilityIos",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "SubmittedFromMobile",
                table: "Services");

            migrationBuilder.AlterColumn<bool>(
                name: "ShowOrder",
                table: "Services",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "SubmittedFromMobileAndroid",
                table: "Services",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SubmittedFromMobileIos",
                table: "Services",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubmittedFromMobileAndroid",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "SubmittedFromMobileIos",
                table: "Services");

            migrationBuilder.AlterColumn<int>(
                name: "ShowOrder",
                table: "Services",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool));

            migrationBuilder.AddColumn<bool>(
                name: "NotEngineService",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequestSubmissionMobileVisibilityAndroid",
                table: "Services",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequestSubmissionMobileVisibilityIos",
                table: "Services",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SubmittedFromMobile",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
