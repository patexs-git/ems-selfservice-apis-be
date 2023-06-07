using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class FixPreviousThreeMigrationsEmployeeIdByDropEmployeeId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_JobApplication_EmployeeProfile_EmployeeId",
            //    table: "JobApplication");

            //migrationBuilder.DropIndex(
            //    name: "IX_JobApplication_EmployeeId",
            //    table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "JobApplication");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                table: "JobApplication",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            //migrationBuilder.CreateIndex(
            //    name: "IX_JobApplication_EmployeeId",
            //    table: "JobApplication",
            //    column: "EmployeeId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_JobApplication_EmployeeProfile_EmployeeId",
            //    table: "JobApplication",
            //    column: "EmployeeId",
            //    principalTable: "EmployeeProfile",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }
    }
}
