using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRotaionTypeColInEMSRotationPlanPreparationTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "EMSRotationPlanPreparations");

            migrationBuilder.AlterColumn<string>(
                name: "EMSRotationPlanPreparationDetails",
                table: "EMSRotationPlanPreparations",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RotationType",
                table: "EMSRotationPlanPreparations",
                maxLength: 255,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RotationType",
                table: "EMSRotationPlanPreparations");

            migrationBuilder.AlterColumn<string>(
                name: "EMSRotationPlanPreparationDetails",
                table: "EMSRotationPlanPreparations",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string));

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "EMSRotationPlanPreparations",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
