using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateTablEmpAndJob5Jun2023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "securityClearanceRequired",
                table: "JobVacancy",
                newName: "SecurityClearanceRequired");

            migrationBuilder.RenameColumn(
                name: "EmployeeclassCode",
                table: "JobVacancy",
                newName: "EmployeeClassCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SecurityClearanceRequired",
                table: "JobVacancy",
                newName: "securityClearanceRequired");

            migrationBuilder.RenameColumn(
                name: "EmployeeClassCode",
                table: "JobVacancy",
                newName: "EmployeeclassCode");
        }
    }
}
