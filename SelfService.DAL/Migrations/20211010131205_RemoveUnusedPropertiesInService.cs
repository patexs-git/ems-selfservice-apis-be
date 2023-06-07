using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveUnusedPropertiesInService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerDepartmentNameAr",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OwnerDepartmentNameEn",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OwnerEmail",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OwnerEmpId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OwnerJobTitleAr",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OwnerJobTitleEn",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OwnerNameAr",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OwnerNameEn",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OwnerPersonId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "TermsAndConditionsAr",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "TermsAndConditionsEn",
                table: "Services");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerDepartmentNameAr",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerDepartmentNameEn",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerEmail",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerEmpId",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerJobTitleAr",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerJobTitleEn",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerNameAr",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerNameEn",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerPersonId",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TermsAndConditionsAr",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TermsAndConditionsEn",
                table: "Services",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
