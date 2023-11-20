using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EmsRotationAddNewPropsInRotationCandidateDest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CostCenterId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerPositionCode",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerPositionNameAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerPositionNameEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostCenterId",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "ManagerPositionCode",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "ManagerPositionNameAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "ManagerPositionNameEn",
                table: "EMSRotationCandidateDestinations");
        }
    }
}
