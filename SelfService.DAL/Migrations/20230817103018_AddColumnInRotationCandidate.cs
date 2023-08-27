using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddColumnInRotationCandidate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsRemoved",
                table: "EmsRotationCandidates",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsExempt",
                table: "EmsRotationCandidates",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsAdded",
                table: "EmsRotationCandidates",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<int>(
                name: "FutureManagerId",
                table: "EmsRotationCandidates",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "JobNameAr",
                table: "EmsRotationCandidates",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobNameEn",
                table: "EmsRotationCandidates",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobNameAr",
                table: "EmsRotationCandidates");

            migrationBuilder.DropColumn(
                name: "JobNameEn",
                table: "EmsRotationCandidates");

            migrationBuilder.AlterColumn<bool>(
                name: "IsRemoved",
                table: "EmsRotationCandidates",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsExempt",
                table: "EmsRotationCandidates",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsAdded",
                table: "EmsRotationCandidates",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FutureManagerId",
                table: "EmsRotationCandidates",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
