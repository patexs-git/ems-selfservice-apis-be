using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateAdminDashboardRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgencyKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "AgencyName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CategoryKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "DesiredLocationKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "DesiredLocationName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "RequesterName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "TobTitle",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "TypeKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "TypeName",
                table: "AdminDashboardRequest");

            migrationBuilder.AddColumn<string>(
                name: "CaseDescription",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartmentKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartmentName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSectorKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSectorName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeCategory",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewDepartmentKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewDepartmentName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewDivisionKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewDivisionName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewGeneralDepartmentKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewGeneralDepartmentName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewLocationKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewLocationName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewSectionKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewSectionName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewSectorKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewSectorName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewUnitKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewUnitName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestOrder",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCaseCategoryKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCaseCategoryName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCaseTypeKey",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCaseTypeName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartDate",
                table: "AdminDashboardRequest",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CaseDescription",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CurrentDepartmentKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CurrentDepartmentName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CurrentSectorKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CurrentSectorName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "EmployeeCategory",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "EmployeeName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewDepartmentKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewDepartmentName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewDivisionKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewDivisionName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewGeneralDepartmentKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewGeneralDepartmentName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewLocationKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewLocationName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewSectionKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewSectionName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewSectorKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewSectorName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewUnitKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "NewUnitName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "RequestOrder",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "SpecialCaseCategoryKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "SpecialCaseCategoryName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "SpecialCaseTypeKey",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "SpecialCaseTypeName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "AdminDashboardRequest");

            migrationBuilder.AddColumn<string>(
                name: "AgencyKey",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AgencyName",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategoryKey",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DesiredLocationKey",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DesiredLocationName",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequesterName",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TobTitle",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TypeKey",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TypeName",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
