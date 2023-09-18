using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateEMSRotationTbls : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmsRotationCandidatesDestintaion_EMSRotationFlows_EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropTable(
                name: "EmsRotationCandidatesOriginal");

            migrationBuilder.DropTable(
                name: "EMSRotationFlows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmsRotationCandidatesDestintaion",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropIndex(
                name: "IX_EmsRotationCandidatesDestintaion_EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "CompensationData",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "CompensationSendBackComment",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "CompensationUser",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "DepartmentNameAr",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "DepartmentNameEn",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "DevisionNameAr",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "DevisionNameEn",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "EmployeeName",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "FutureManagerId",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "FutureManagerNameAr",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "FutureManagerNameEn",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "FuturePortId",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "FuturePortNameAr",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "FuturePortNameEn",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentNameAr",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentNameEn",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "HRBPUser",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "HRData",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "IsAdded",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "IsExempt",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "IsSendBack",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "JobNameAr",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "JobNameEn",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "PreferedPort",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "ReasonOfUpdate",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "SectorNameAr",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "SectorNameEn",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "UnitNameAr",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "UnitNameEn",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.RenameTable(
                name: "EmsRotationCandidatesDestintaion",
                newName: "EMSRotationCandidateDestinations");

            migrationBuilder.AlterColumn<string>(
                name: "UnitId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SectorId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RequestOrder",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GeneralDepartmentId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DevisionId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DepartmentId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompensationDirectorSendBackComment",
                table: "EMSRotationCandidateDestinations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DidCompensationDirectorSendBack",
                table: "EMSRotationCandidateDestinations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNameAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNameEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HRBPData",
                table: "EMSRotationCandidateDestinations",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasFinancialImpact",
                table: "EMSRotationCandidateDestinations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobCode",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastCompensationData",
                table: "EMSRotationCandidateDestinations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerNameAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerNameEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OldCompensationData",
                table: "EMSRotationCandidateDestinations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionCode",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionTitleAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionTitleEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionId",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitAr",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitEn",
                table: "EMSRotationCandidateDestinations",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EMSRotationCandidateDestinations",
                table: "EMSRotationCandidateDestinations",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "EMSRotationRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EffectiveDate = table.Column<DateTime>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    RequestType = table.Column<string>(maxLength: 255, nullable: true),
                    SectorId = table.Column<string>(maxLength: 255, nullable: true),
                    SectorEn = table.Column<string>(maxLength: 255, nullable: true),
                    SectorAr = table.Column<string>(maxLength: 255, nullable: true),
                    RotationPeriodType = table.Column<string>(maxLength: 255, nullable: true),
                    NumberOfEmployees = table.Column<decimal>(nullable: false),
                    IsGovernorApprove = table.Column<bool>(nullable: true),
                    EMSRotationPlanPreparationId = table.Column<Guid>(nullable: true),
                    RequestOrder = table.Column<string>(maxLength: 255, nullable: true),
                    RequestId = table.Column<Guid>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    CreatedByEmpId = table.Column<string>(maxLength: 255, nullable: true),
                    CreatedByEmpEmail = table.Column<string>(maxLength: 255, nullable: true),
                    RequestStatusId = table.Column<int>(nullable: true),
                    RequestPendingOnId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSRotationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSRotationRequests_EMSRotationPlanPreparations_EMSRotationPlanPreparationId",
                        column: x => x.EMSRotationPlanPreparationId,
                        principalTable: "EMSRotationPlanPreparations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EMSRotationRequests_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EMSRotationRequests_RequestPendingOns_RequestPendingOnId",
                        column: x => x.RequestPendingOnId,
                        principalTable: "RequestPendingOns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EMSRotationRequests_RequestStatuses_RequestStatusId",
                        column: x => x.RequestStatusId,
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EMSRotationCandidates",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(maxLength: 255, nullable: true),
                    EmployeeId = table.Column<string>(maxLength: 255, nullable: true),
                    EmployeeNameEn = table.Column<string>(maxLength: 255, nullable: true),
                    EmployeeNameAr = table.Column<string>(maxLength: 255, nullable: true),
                    PositionCode = table.Column<string>(maxLength: 255, nullable: true),
                    PositionTitleAr = table.Column<string>(maxLength: 255, nullable: true),
                    PositionTitleEn = table.Column<string>(maxLength: 255, nullable: true),
                    ManagerId = table.Column<string>(maxLength: 255, nullable: true),
                    ManagerNameAr = table.Column<string>(maxLength: 255, nullable: true),
                    ManagerNameEn = table.Column<string>(maxLength: 255, nullable: true),
                    JobCode = table.Column<string>(maxLength: 255, nullable: true),
                    JobTitleAr = table.Column<string>(maxLength: 255, nullable: true),
                    JobTitleEn = table.Column<string>(maxLength: 255, nullable: true),
                    LocationId = table.Column<string>(maxLength: 255, nullable: true),
                    LocationAr = table.Column<string>(maxLength: 255, nullable: true),
                    LocationEn = table.Column<string>(maxLength: 255, nullable: true),
                    SectorId = table.Column<string>(maxLength: 255, nullable: true),
                    SectorAr = table.Column<string>(maxLength: 255, nullable: true),
                    SectorEn = table.Column<string>(maxLength: 255, nullable: true),
                    GeneralDepartmentId = table.Column<string>(maxLength: 255, nullable: true),
                    GeneralDepartmentAr = table.Column<string>(maxLength: 255, nullable: true),
                    GeneralDepartmentEn = table.Column<string>(maxLength: 255, nullable: true),
                    DepartmentId = table.Column<string>(maxLength: 255, nullable: true),
                    DepartmentAr = table.Column<string>(maxLength: 255, nullable: true),
                    DepartmentEn = table.Column<string>(maxLength: 255, nullable: true),
                    DevisionId = table.Column<string>(maxLength: 255, nullable: true),
                    DevisionAr = table.Column<string>(maxLength: 255, nullable: true),
                    DevisionEn = table.Column<string>(maxLength: 255, nullable: true),
                    SectionId = table.Column<string>(maxLength: 255, nullable: true),
                    SectionAr = table.Column<string>(maxLength: 255, nullable: true),
                    SectionEn = table.Column<string>(maxLength: 255, nullable: true),
                    UnitId = table.Column<string>(maxLength: 255, nullable: true),
                    UnitAr = table.Column<string>(maxLength: 255, nullable: true),
                    UnitEn = table.Column<string>(maxLength: 255, nullable: true),
                    Grade = table.Column<string>(maxLength: 255, nullable: true),
                    CategoryAr = table.Column<string>(maxLength: 255, nullable: true),
                    CategoryEn = table.Column<string>(maxLength: 255, nullable: true),
                    Email = table.Column<string>(maxLength: 255, nullable: true),
                    Mobile = table.Column<string>(maxLength: 255, nullable: true),
                    Experience = table.Column<string>(nullable: true),
                    IsPreferredLocation = table.Column<bool>(nullable: false),
                    MobilityScore = table.Column<float>(nullable: true),
                    SpecialCaseScore = table.Column<float>(nullable: true),
                    SeizureScore = table.Column<float>(nullable: true),
                    CompensationFocalPoint = table.Column<string>(maxLength: 255, nullable: true),
                    HRBPFocalPoint = table.Column<string>(maxLength: 255, nullable: true),
                    EMSRotationRequestId = table.Column<Guid>(nullable: false),
                    EMSRotationCandidateDestinationId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSRotationCandidates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSRotationCandidates_EMSRotationCandidateDestinations_EMSRotationCandidateDestinationId",
                        column: x => x.EMSRotationCandidateDestinationId,
                        principalTable: "EMSRotationCandidateDestinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EMSRotationCandidates_EMSRotationRequests_EMSRotationRequestId",
                        column: x => x.EMSRotationRequestId,
                        principalTable: "EMSRotationRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationCandidates_EMSRotationCandidateDestinationId",
                table: "EMSRotationCandidates",
                column: "EMSRotationCandidateDestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationCandidates_EMSRotationRequestId",
                table: "EMSRotationCandidates",
                column: "EMSRotationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationRequests_EMSRotationPlanPreparationId",
                table: "EMSRotationRequests",
                column: "EMSRotationPlanPreparationId",
                unique: true,
                filter: "[EMSRotationPlanPreparationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationRequests_RequestId",
                table: "EMSRotationRequests",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationRequests_RequestPendingOnId",
                table: "EMSRotationRequests",
                column: "RequestPendingOnId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationRequests_RequestStatusId",
                table: "EMSRotationRequests",
                column: "RequestStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_EMSRotationCandidateDestinations_EMSRotationCandidates_Id",
                table: "EMSRotationCandidateDestinations",
                column: "Id",
                principalTable: "EMSRotationCandidates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSRotationCandidateDestinations_EMSRotationCandidates_Id",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropTable(
                name: "EMSRotationCandidates");

            migrationBuilder.DropTable(
                name: "EMSRotationRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EMSRotationCandidateDestinations",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "CompensationDirectorSendBackComment",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "DepartmentAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "DepartmentEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "DevisionAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "DevisionEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "DidCompensationDirectorSendBack",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "EmployeeNameAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "EmployeeNameEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "HRBPData",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "HasFinancialImpact",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "JobCode",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "JobTitleAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "JobTitleEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "LastCompensationData",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "LocationAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "LocationEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "ManagerNameAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "ManagerNameEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "OldCompensationData",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "PositionCode",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "PositionTitleAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "PositionTitleEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "SectionAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "SectionEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "SectorAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "SectorEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "UnitAr",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "UnitEn",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.RenameTable(
                name: "EMSRotationCandidateDestinations",
                newName: "EmsRotationCandidatesDestintaion");

            migrationBuilder.AlterColumn<string>(
                name: "UnitId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SectorId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RequestOrder",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GeneralDepartmentId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DevisionId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DepartmentId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompensationData",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompensationSendBackComment",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompensationUser",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentNameAr",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentNameEn",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionNameAr",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionNameEn",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveDate",
                table: "EmsRotationCandidatesDestintaion",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeName",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerNameAr",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerNameEn",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FuturePortId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FuturePortNameAr",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FuturePortNameEn",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentNameAr",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentNameEn",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HRBPUser",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HRData",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdded",
                table: "EmsRotationCandidatesDestintaion",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsExempt",
                table: "EmsRotationCandidatesDestintaion",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EmsRotationCandidatesDestintaion",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSendBack",
                table: "EmsRotationCandidatesDestintaion",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobId",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobNameAr",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobNameEn",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PreferedPort",
                table: "EmsRotationCandidatesDestintaion",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReasonOfUpdate",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorNameAr",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectorNameEn",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitNameAr",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitNameEn",
                table: "EmsRotationCandidatesDestintaion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmsRotationCandidatesDestintaion",
                table: "EmsRotationCandidatesDestintaion",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "EMSRotationFlows",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Grade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasFinanicalImpact = table.Column<bool>(type: "bit", nullable: true),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestOrder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RotationPeriodType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSRotationFlows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSRotationFlows_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmsRotationCandidatesOriginal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompensationUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DevisionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DevisionNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DevisionNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EMSRotationFlowId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FutureManagerId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FutureManagerNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FutureManagerNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FuturePortId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FuturePortNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FuturePortNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneralDepartmentId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneralDepartmentNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneralDepartmentNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HRBPUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreferedPort = table.Column<bool>(type: "bit", nullable: false),
                    ReasonOfUpdate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestOrder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectorId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectorNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectorNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmsRotationCandidatesOriginal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmsRotationCandidatesOriginal_EMSRotationFlows_EMSRotationFlowId",
                        column: x => x.EMSRotationFlowId,
                        principalTable: "EMSRotationFlows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmsRotationCandidatesDestintaion_EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion",
                column: "EMSRotationFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_EmsRotationCandidatesOriginal_EMSRotationFlowId",
                table: "EmsRotationCandidatesOriginal",
                column: "EMSRotationFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationFlows_RequestId",
                table: "EMSRotationFlows",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmsRotationCandidatesDestintaion_EMSRotationFlows_EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion",
                column: "EMSRotationFlowId",
                principalTable: "EMSRotationFlows",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
