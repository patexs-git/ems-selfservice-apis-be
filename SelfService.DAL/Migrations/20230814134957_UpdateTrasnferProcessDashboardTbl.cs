using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateTrasnferProcessDashboardTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentLocationAr",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentLocationEn",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.CreateIndex(
                name: "IX_EMSMobilityFillVacancies_StatusId",
                table: "EMSMobilityFillVacancies",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_EMSMobilityFillVacancies_RequestStatuses_StatusId",
                table: "EMSMobilityFillVacancies",
                column: "StatusId",
                principalTable: "RequestStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSMobilityFillVacancies_RequestStatuses_StatusId",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.DropIndex(
                name: "IX_EMSMobilityFillVacancies_StatusId",
                table: "EMSMobilityFillVacancies");

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocationAr",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocationEn",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
