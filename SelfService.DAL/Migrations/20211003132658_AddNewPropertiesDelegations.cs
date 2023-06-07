using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPropertiesDelegations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DelegateFromNameAr",
                table: "Delegations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DelegateToNameAr",
                table: "Delegations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DelegateFromNameAr",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "DelegateToNameAr",
                table: "Delegations");
        }
    }
}
