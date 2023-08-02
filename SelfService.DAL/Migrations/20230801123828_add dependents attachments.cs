using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class adddependentsattachments : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FamilyCardAttachment",
                table: "Dependent",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalIdAttachment",
                table: "Dependent",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParentsFamilyCardAttachment",
                table: "Dependent",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FamilyCardAttachment",
                table: "Dependent");

            migrationBuilder.DropColumn(
                name: "NationalIdAttachment",
                table: "Dependent");

            migrationBuilder.DropColumn(
                name: "ParentsFamilyCardAttachment",
                table: "Dependent");
        }
    }
}
