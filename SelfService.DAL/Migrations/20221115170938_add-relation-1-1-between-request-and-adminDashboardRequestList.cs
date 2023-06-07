using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addrelation11betweenrequestandadminDashboardRequestList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "AdminDashboardRequest",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_AdminDashboardRequest_RequestId",
                table: "AdminDashboardRequest",
                column: "RequestId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AdminDashboardRequest_Requests_RequestId",
                table: "AdminDashboardRequest",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdminDashboardRequest_Requests_RequestId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropIndex(
                name: "IX_AdminDashboardRequest_RequestId",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "AdminDashboardRequest");
        }
    }
}
