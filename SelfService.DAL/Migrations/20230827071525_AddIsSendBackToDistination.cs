using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddIsSendBackToDistination : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompensationSendBackComment",
                table: "EmsRotationCandidatesDestintaion",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSendBack",
                table: "EmsRotationCandidatesDestintaion",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompensationSendBackComment",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "IsSendBack",
                table: "EmsRotationCandidatesDestintaion");
        }
    }
}
