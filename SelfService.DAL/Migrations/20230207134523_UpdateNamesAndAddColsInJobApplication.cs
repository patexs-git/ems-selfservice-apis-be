using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateNamesAndAddColsInJobApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GeneralDepartment",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "LocationNameAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "LocationNameEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Sector",
                table: "JobApplication");

            migrationBuilder.AddColumn<string>(
                name: "DepartmentAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentId",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionId",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionIdAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionIdEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentId",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionId",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorId",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitId",
                table: "JobApplication",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "DepartmentEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "DevisionId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "DevisionIdAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "DevisionIdEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "LocationAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "LocationEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SectionAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SectionEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SectorAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SectorEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "UnitAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "UnitEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "JobApplication");

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartment",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationNameAr",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationNameEn",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sector",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
