using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Update2JobApplicationTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "HandoverDate",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedByNameAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedByNameEn",
                table: "JobApplication",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HandoverDate",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "RejectedByNameAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "RejectedByNameEn",
                table: "JobApplication");
        }
    }
}
