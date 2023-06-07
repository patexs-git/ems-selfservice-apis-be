using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class update_admin_dashboard_for_special_transfer_request : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "AdminDashboardRequest");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedDate",
                table: "AdminDashboardRequest",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "AdminDashboardRequest",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByEmail",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByNameAr",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByNameEn",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedicalRiskStatus",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestPendingOnId",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdminDashboardRequest_RequestPendingOnId",
                table: "AdminDashboardRequest",
                column: "RequestPendingOnId");

            migrationBuilder.CreateIndex(
                name: "IX_AdminDashboardRequest_StatusId",
                table: "AdminDashboardRequest",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdminDashboardRequest_RequestPendingOns_RequestPendingOnId",
                table: "AdminDashboardRequest",
                column: "RequestPendingOnId",
                principalTable: "RequestPendingOns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AdminDashboardRequest_RequestStatuses_StatusId",
                table: "AdminDashboardRequest",
                column: "StatusId",
                principalTable: "RequestStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdminDashboardRequest_RequestPendingOns_RequestPendingOnId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_AdminDashboardRequest_RequestStatuses_StatusId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropIndex(
                name: "IX_AdminDashboardRequest_RequestPendingOnId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropIndex(
                name: "IX_AdminDashboardRequest_StatusId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CreatedByEmail",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CreatedByNameAr",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CreatedByNameEn",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "MedicalRiskStatus",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "RequestPendingOnId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "AdminDashboardRequest");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedDate",
                table: "AdminDashboardRequest",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "AdminDashboardRequest",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime));

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "AdminDashboardRequest",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
