using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateAdminDashboardRequestTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "AdminDashboardRequest",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "AdminDashboardRequest",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "AdminDashboardRequest");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "AdminDashboardRequest");
        }
    }
}
