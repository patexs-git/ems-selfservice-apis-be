using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EditSomeColumnsInDashboard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentLineManager",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.AddColumn<string>(
                name: "CurrentManagerId",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureJobCode",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FutureManagerId",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestOrder",
                table: "EMSTransferProcesRequestsDashboards",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "EMSExceptionTransferRequestsDashboards",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMSTransferProcesRequestsDashboards_RequestId",
                table: "EMSTransferProcesRequestsDashboards",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSTempAssignmentRequestsDashboards_RequestId",
                table: "EMSTempAssignmentRequestsDashboards",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSExceptionTransferRequestsDashboards_RequestId",
                table: "EMSExceptionTransferRequestsDashboards",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_EMSExceptionTransferRequestsDashboards_Requests_RequestId",
                table: "EMSExceptionTransferRequestsDashboards",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EMSTempAssignmentRequestsDashboards_Requests_RequestId",
                table: "EMSTempAssignmentRequestsDashboards",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EMSTransferProcesRequestsDashboards_Requests_RequestId",
                table: "EMSTransferProcesRequestsDashboards",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSExceptionTransferRequestsDashboards_Requests_RequestId",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.DropForeignKey(
                name: "FK_EMSTempAssignmentRequestsDashboards_Requests_RequestId",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropForeignKey(
                name: "FK_EMSTransferProcesRequestsDashboards_Requests_RequestId",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropIndex(
                name: "IX_EMSTransferProcesRequestsDashboards_RequestId",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropIndex(
                name: "IX_EMSTempAssignmentRequestsDashboards_RequestId",
                table: "EMSTempAssignmentRequestsDashboards");

            migrationBuilder.DropIndex(
                name: "IX_EMSExceptionTransferRequestsDashboards_RequestId",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "CurrentManagerId",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureJobCode",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "FutureManagerId",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequestOrder",
                table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "EMSExceptionTransferRequestsDashboards");

            migrationBuilder.AddColumn<string>(
                name: "CurrentLineManager",
                table: "EMSTransferProcesRequestsDashboards",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
