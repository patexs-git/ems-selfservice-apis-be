using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewColumnsToRequestTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdditionalFormCode",
                table: "Requests",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdditionalFormVersion",
                table: "Requests",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalFormCode",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "AdditionalFormVersion",
                table: "Requests");
        }
    }
}
