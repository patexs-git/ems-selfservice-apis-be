using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class FixPreviousThreeMigrationsBeforLastOneEmployeeIdByAddingEmployeeIdNewTypeAndRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeProfileId",
                table: "JobApplication",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_EmployeeProfileId",
                table: "JobApplication",
                column: "EmployeeProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_EmployeeProfile_EmployeeProfileId",
                table: "JobApplication",
                column: "EmployeeProfileId",
                principalTable: "EmployeeProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_EmployeeProfile_EmployeeProfileId",
                table: "JobApplication");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_EmployeeProfileId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "EmployeeProfileId",
                table: "JobApplication");
        }
    }
}
