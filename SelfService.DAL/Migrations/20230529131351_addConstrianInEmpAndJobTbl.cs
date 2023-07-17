using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addConstrianInEmpAndJobTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobCode",
                table: "EmployeeProfile");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "JobVacancy",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmploymentTypDescriptionAr",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmploymentTypDescriptionEn",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "securityClearanceRequired",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_Code",
                table: "JobVacancy",
                column: "Code",
                unique: true,
                filter: "[Code] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_Code",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EmploymentTypDescriptionAr",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EmploymentTypDescriptionEn",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "securityClearanceRequired",
                table: "JobVacancy");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobCode",
                table: "EmployeeProfile",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
