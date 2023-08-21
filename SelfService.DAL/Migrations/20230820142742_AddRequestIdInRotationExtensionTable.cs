using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRequestIdInRotationExtensionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "EMSRotationExtensionRequestsDashboards",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationExtensionRequestsDashboards_RequestId",
                table: "EMSRotationExtensionRequestsDashboards",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_EMSRotationExtensionRequestsDashboards_Requests_RequestId",
                table: "EMSRotationExtensionRequestsDashboards",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSRotationExtensionRequestsDashboards_Requests_RequestId",
                table: "EMSRotationExtensionRequestsDashboards");

            migrationBuilder.DropIndex(
                name: "IX_EMSRotationExtensionRequestsDashboards_RequestId",
                table: "EMSRotationExtensionRequestsDashboards");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "EMSRotationExtensionRequestsDashboards");
        }
    }
}
