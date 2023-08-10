using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddEMSRotationExtensionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FutureJobTitle",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.AddColumn<string>(
                name: "FutureJobTitleAr",
                table: "EMSExceptionTransferRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureJobTitleEn",
                table: "EMSExceptionTransferRequestsDashboards",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EMSRotationExtensionRequestsDashboards",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    RequestDate = table.Column<DateTime>(nullable: true),
                    PendingOnRoleEn = table.Column<string>(nullable: true),
                    PendingOnRoleAr = table.Column<string>(nullable: true),
                    StatusId = table.Column<int>(nullable: false),
                    StatusEn = table.Column<string>(nullable: true),
                    StatusAr = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    EmployeeId = table.Column<int>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    EnrollDate = table.Column<DateTime>(nullable: true),
                    CurrentSectorId = table.Column<string>(nullable: true),
                    CurrentSectorEn = table.Column<string>(nullable: true),
                    CurrentSectorAr = table.Column<string>(nullable: true),
                    CurrentGeneralDepartmentEn = table.Column<string>(nullable: true),
                    CurrentGeneralDepartmentAr = table.Column<string>(nullable: true),
                    CurrentLocationId = table.Column<string>(nullable: true),
                    CurrentLocationEn = table.Column<string>(nullable: true),
                    CurrentLocationAr = table.Column<string>(nullable: true),
                    CurrentLineManager = table.Column<string>(nullable: true),
                    CurrentJobCode = table.Column<string>(nullable: true),
                    CurrentJobNameEn = table.Column<string>(nullable: true),
                    CurrentJobNameAr = table.Column<string>(nullable: true),
                    CurrentGradeId = table.Column<string>(nullable: true),
                    CurrentGradeEn = table.Column<string>(nullable: true),
                    CurrentGradeAr = table.Column<string>(nullable: true),
                    ExtensionDate = table.Column<DateTime>(nullable: true),
                    Justification = table.Column<string>(nullable: true),
                    RequesterLastUpdateDate = table.Column<DateTime>(nullable: true),
                    SecondManagerActionEn = table.Column<string>(nullable: true),
                    SecondManagerActionAr = table.Column<string>(nullable: true),
                    SecondManagerActionDate = table.Column<DateTime>(nullable: true),
                    SecondManagerNote = table.Column<string>(nullable: true),
                    GMOfBUActionAr = table.Column<string>(nullable: true),
                    GMOfBUActionEn = table.Column<string>(nullable: true),
                    GMOfBUActionNote = table.Column<string>(nullable: true),
                    GMOfBUActionDate = table.Column<DateTime>(nullable: true),
                    OdTeamActionAr = table.Column<string>(nullable: true),
                    OdTeamActionEn = table.Column<string>(nullable: true),
                    OdTeamActionNote = table.Column<string>(nullable: true),
                    OdTeamActionDate = table.Column<DateTime>(nullable: true),
                    OdDirectorActionAr = table.Column<string>(nullable: true),
                    OdDirectorActionEn = table.Column<string>(nullable: true),
                    OdDirectorActionNote = table.Column<string>(nullable: true),
                    OdDirectorActionDate = table.Column<DateTime>(nullable: true),
                    HrbpActionAr = table.Column<string>(nullable: true),
                    HrbpActionEn = table.Column<string>(nullable: true),
                    HrbpActionNote = table.Column<string>(nullable: true),
                    HrbpActionDate = table.Column<DateTime>(nullable: true),
                    HrbpDirectorActionAr = table.Column<string>(nullable: true),
                    HrbpDirectorActionEn = table.Column<string>(nullable: true),
                    HrbpDirectorActionNote = table.Column<string>(nullable: true),
                    HrbpDirectorActionDate = table.Column<DateTime>(nullable: true),
                    CompensationTeamActionAr = table.Column<string>(nullable: true),
                    CompensationTeamActionEn = table.Column<string>(nullable: true),
                    CompensationTeamActionNote = table.Column<string>(nullable: true),
                    CompensationTeamActionDate = table.Column<DateTime>(nullable: true),
                    CompensationDirectorActionAr = table.Column<string>(nullable: true),
                    CompensationDirectorActionEn = table.Column<string>(nullable: true),
                    CompensationDirectorActionNote = table.Column<string>(nullable: true),
                    CompensationDirectorActionDate = table.Column<DateTime>(nullable: true),
                    CurrentDeputyGovernorOfBUActionAr = table.Column<string>(nullable: true),
                    CurrentDeputyGovernorOfBUActionEn = table.Column<string>(nullable: true),
                    CurrentDeputyGovernorOfBUActionNote = table.Column<string>(nullable: true),
                    CurrentDeputyGovernorOfBUActionDate = table.Column<DateTime>(nullable: true),
                    DeputyGovernorOfHCActionAr = table.Column<string>(nullable: true),
                    DeputyGovernorOfHCActionEn = table.Column<string>(nullable: true),
                    DeputyGovernorOfHCActionNote = table.Column<string>(nullable: true),
                    DeputyGovernorOfHCActionDate = table.Column<DateTime>(nullable: true),
                    GovernorActionEn = table.Column<string>(nullable: true),
                    GovernorActionAr = table.Column<string>(nullable: true),
                    GovernorActionNote = table.Column<string>(nullable: true),
                    GovernorActionDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSRotationExtensionRequestsDashboards", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSRotationExtensionRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureJobTitleAr",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureJobTitleEn",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.AddColumn<string>(
                name: "FutureJobTitle",
                table: "EMSExceptionTransferRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
