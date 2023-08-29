using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewColsInEmployeeExemptionTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "LocationNameAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "LocationNameEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "SectorNameAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "SectorNameEn",
                table: "EmployeeExemptions");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "EMSRotationPlanPreparations",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SectorId",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedById",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LocationId",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeNameEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeNameAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentId",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DivisionAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DivisionEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DivisionId",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentId",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobCode",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionId",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitAr",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitEn",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitId",
                table: "EmployeeExemptions",
                maxLength: 255,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "DepartmentEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "DivisionAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "DivisionEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "DivisionId",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentId",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "JobCode",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "JobTitleAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "JobTitleEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "LocationAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "LocationEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "SectionAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "SectionEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "SectorAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "SectorEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "UnitAr",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "UnitEn",
                table: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "EmployeeExemptions");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "EMSRotationPlanPreparations",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SectorId",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedById",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LocationId",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeNameEn",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeNameAr",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationNameAr",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationNameEn",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorNameAr",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorNameEn",
                table: "EmployeeExemptions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
