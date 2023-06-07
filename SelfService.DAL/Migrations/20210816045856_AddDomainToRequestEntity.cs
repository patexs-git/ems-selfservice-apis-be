using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddDomainToRequestEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedByEmpDomain",
                table: "Requests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedForEmpDomain",
                table: "Requests",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedByEmpDomain",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "CreatedForEmpDomain",
                table: "Requests");
        }
    }
}
