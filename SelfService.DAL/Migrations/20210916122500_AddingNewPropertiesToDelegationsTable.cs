using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddingNewPropertiesToDelegationsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DelegateFromUserName",
                table: "Delegations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DelegateToUserName",
                table: "Delegations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DelegateFromUserName",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "DelegateToUserName",
                table: "Delegations");
        }
    }
}
