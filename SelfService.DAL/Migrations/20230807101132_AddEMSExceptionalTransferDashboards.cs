using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddEMSExceptionalTransferDashboards : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentDepartment",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDivision",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentGeneralDepartment",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLocation",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSection",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSector",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentUnit",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureManagerAction",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequesterManagerAction",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SecondManagerAction",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDepartment",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDivision",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingGeneralDepartment",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSection",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSector",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingUnit",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDepartment",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLocation",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSection",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FromDate",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequestNo",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "ToDate",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDepartment",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingLocation",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSection",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartmentAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartmentEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDivisionAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDivisionEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentGeneralDepartmentAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentGeneralDepartmentEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocationAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocationEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSectionAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSectionEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSectorAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSectorEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentUnitAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentUnitEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerActionAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerActionEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequesterManagerActionAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequesterManagerActionEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondManagerActionAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondManagerActionEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDepartmentAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDepartmentEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDivisionAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDivisionEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingGeneralDepartmentAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingGeneralDepartmentEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSectionAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSectionEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSectorAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSectorEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingUnitAr",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingUnitEn",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartmentAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartmentEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocationAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocationEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSectionAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSectionEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MovingFromDate",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MovingToDate",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestOrder",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDepartmentAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDepartmentEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingLocationAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingLocationEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSectionAr",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSectionEn",
                table: "EMSTempAssignmentRequestsDashboards",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EMSExceptionTransferRequestsDashboards",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    RequestDate = table.Column<DateTime>(nullable: true),
                    PendingOnRoleEn = table.Column<string>(nullable: true),
                    PendingOnRoleAr = table.Column<string>(nullable: true),
                    statusId = table.Column<int>(nullable: false),
                    statusEn = table.Column<string>(nullable: true),
                    statusAr = table.Column<string>(nullable: true),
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
                    CurrentJobTitle = table.Column<string>(nullable: true),
                    FutureSectorId = table.Column<string>(nullable: true),
                    FutureSectorEn = table.Column<string>(nullable: true),
                    FutureSectorAr = table.Column<string>(nullable: true),
                    FutureGeneralDepartmentEn = table.Column<string>(nullable: true),
                    FutureGeneralDepartmentAr = table.Column<string>(nullable: true),
                    FutureLocationId = table.Column<string>(nullable: true),
                    FutureLocationEn = table.Column<string>(nullable: true),
                    FutureLocationAr = table.Column<string>(nullable: true),
                    FutureJobCode = table.Column<string>(nullable: true),
                    FutureJobTitle = table.Column<string>(nullable: true),
                    MovingDate = table.Column<DateTime>(nullable: true),
                    Justification = table.Column<string>(nullable: true),
                    RequesterLastUpdateDate = table.Column<DateTime>(nullable: true),
                    RequesterManagerActionEn = table.Column<string>(nullable: true),
                    RequesterManagerActionAr = table.Column<string>(nullable: true),
                    RequesterManagerActionDate = table.Column<DateTime>(nullable: true),
                    RequesterManagerActionNote = table.Column<string>(nullable: true),
                    HrbpActionAr = table.Column<string>(nullable: true),
                    HrbpActionEn = table.Column<string>(nullable: true),
                    HrbpActionNote = table.Column<string>(nullable: true),
                    HrbpActionDate = table.Column<DateTime>(nullable: true),
                    HrbpDirectorActionAr = table.Column<string>(nullable: true),
                    HrbpDirectorActionEn = table.Column<string>(nullable: true),
                    HrbpDirectorActionNote = table.Column<string>(nullable: true),
                    HrbpDirectorActionDate = table.Column<DateTime>(nullable: true),
                    GMOfHiringActionAr = table.Column<string>(nullable: true),
                    GMOfHiringActionEn = table.Column<string>(nullable: true),
                    GMOfHiringActionNote = table.Column<string>(nullable: true),
                    GMOfHiringActionDate = table.Column<DateTime>(nullable: true),
                    OdTeamActionAr = table.Column<string>(nullable: true),
                    OdTeamActionEn = table.Column<string>(nullable: true),
                    OdTeamActionNote = table.Column<string>(nullable: true),
                    OdTeamActionDate = table.Column<DateTime>(nullable: true),
                    OdDirectorActionAr = table.Column<string>(nullable: true),
                    OdDirectorActionEn = table.Column<string>(nullable: true),
                    OdDirectorActionNote = table.Column<string>(nullable: true),
                    OdDirectorActionDate = table.Column<DateTime>(nullable: true),
                    CompensationTeamActionAr = table.Column<string>(nullable: true),
                    CompensationTeamActionEn = table.Column<string>(nullable: true),
                    CompensationTeamActionNote = table.Column<string>(nullable: true),
                    CompensationTeamActionDate = table.Column<DateTime>(nullable: true),
                    CompensationDirectorActionAr = table.Column<string>(nullable: true),
                    CompensationDirectorActionEn = table.Column<string>(nullable: true),
                    CompensationDirectorActionNote = table.Column<string>(nullable: true),
                    CompensationDirectorActionDate = table.Column<DateTime>(nullable: true),
                    ViceDeputyGovernorOfCurrSectorActionAr = table.Column<string>(nullable: true),
                    ViceDeputyGovernorOfCurrSectorActionEn = table.Column<string>(nullable: true),
                    ViceDeputyGovernorOfCurrSectorActionNote = table.Column<string>(nullable: true),
                    ViceDeputyGovernorOfCurrSectorActionDate = table.Column<DateTime>(nullable: true),
                    ViceDeputyGovernorOfFutureSectorActionAr = table.Column<string>(nullable: true),
                    ViceDeputyGovernorOfFutureSectorActionEn = table.Column<string>(nullable: true),
                    ViceDeputyGovernorOfFutureSectorActionNote = table.Column<string>(nullable: true),
                    ViceDeputyGovernorOfFutureSectorActionDate = table.Column<DateTime>(nullable: true),
                    DeputyGovernorOfHCActionEn = table.Column<string>(nullable: true),
                    DeputyGovernorOfHCActionAr = table.Column<string>(nullable: true),
                    DeputyGovernorOfHCActionNote = table.Column<string>(nullable: true),
                    DeputyGovernorOfHCActionDate = table.Column<DateTime>(nullable: true),
                    GovernorOfHCActionEn = table.Column<string>(nullable: true),
                    GovernorOfHCActionAr = table.Column<string>(nullable: true),
                    GovernorOfHCActionNote = table.Column<string>(nullable: true),
                    GovernorOfHCActionDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSExceptionTransferRequestsDashboards", x => x.Id);
                });

            //migrationBuilder.AddForeignKey(
            //    name: "FK_EMSTempAssignmentRequestsDashboards_RequestStatuses_statusId",
            //    table: "EMSTempAssignmentRequestsDashboards",
            //    column: "statusId",
            //    principalTable: "RequestStatuses",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_EMSTransferProcesRequestsDashboards_RequestStatuses_StatusId",
            //    table: "EMSTransferProcesRequestsDashboards",
            //    column: "StatusId",
            //    principalTable: "RequestStatuses",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_EMSTempAssignmentRequestsDashboards_RequestStatuses_statusId",
            //    table: "EMSTempAssignmentRequestsDashboards");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_EMSTransferProcesRequestsDashboards_RequestStatuses_StatusId",
            //    table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropTable(
                name: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDepartmentAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDepartmentEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDivisionAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDivisionEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentGeneralDepartmentAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentGeneralDepartmentEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLocationAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLocationEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSectionAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSectionEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSectorAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSectorEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentUnitAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentUnitEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureManagerActionAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureManagerActionEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequesterManagerActionAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequesterManagerActionEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SecondManagerActionAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "SecondManagerActionEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDepartmentAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDepartmentEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDivisionAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDivisionEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingGeneralDepartmentAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingGeneralDepartmentEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSectionAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSectionEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSectorAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSectorEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingUnitAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingUnitEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDepartmentAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentDepartmentEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLocationAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLocationEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSectionAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentSectionEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "MovingFromDate",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "MovingToDate",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequestOrder",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDepartmentAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingDepartmentEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingLocationAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingLocationEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSectionAr",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "UpComingSectionEn",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "EMSTransferProcesRequestsDashboards",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartment",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDivision",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentGeneralDepartment",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocation",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSection",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSector",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentUnit",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerAction",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequesterManagerAction",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondManagerAction",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDepartment",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDivision",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingGeneralDepartment",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSection",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSector",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingUnit",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentDepartment",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocation",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentSection",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FromDate",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestNo",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ToDate",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingDepartment",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingLocation",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpComingSection",
                table: "EMSTempAssignmentRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
