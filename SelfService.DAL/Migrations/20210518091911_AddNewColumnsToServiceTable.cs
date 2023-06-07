using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewColumnsToServiceTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayServiceNameAr",
                table: "Surveys",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisplayServiceNameEn",
                table: "Surveys",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisplayNameAr",
                table: "Services",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DisplayNameEn",
                table: "Services",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ListNameAr",
                table: "Services",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ListNameEn",
                table: "Services",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayServiceNameAr",
                table: "Surveys");

            migrationBuilder.DropColumn(
                name: "DisplayServiceNameEn",
                table: "Surveys");

            migrationBuilder.DropColumn(
                name: "DisplayNameAr",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "DisplayNameEn",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ListNameAr",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ListNameEn",
                table: "Services");
        }
    }
}
