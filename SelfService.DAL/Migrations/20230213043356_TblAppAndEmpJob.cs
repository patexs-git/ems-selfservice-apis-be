using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class TblAppAndEmpJob : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMatching",
                table: "JobApplication");

            //migrationBuilder.AlterColumn<Guid>(
            //    name: "EmployeeId",
            //    table: "JobApplication",
            //    nullable: false,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)",
            //    oldNullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "EmployeeCod",
            //    table: "JobApplication",
            //    nullable: true);

            //column EmployeeProfileId doesn't exist in JobApplication entity as per commit 315f6df7
            //migrationBuilder.AddColumn<Guid>(
            //    name: "EmployeeProfileId",
            //    table: "JobApplication",
            //    nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeEmail",
                table: "EmployeesJobVacancies",
                nullable: true);

            //column EmployeeProfileId doesn't exist in JobApplication entity as per commit 315f6df7
            //migrationBuilder.CreateIndex(
            //    name: "IX_JobApplication_EmployeeProfileId",
            //    table: "JobApplication",
            //    column: "EmployeeProfileId");

            //column EmployeeProfileId doesn't exist in JobApplication entity as per commit 315f6df7
            //migrationBuilder.AddForeignKey(
            //    name: "FK_JobApplication_EmployeeProfile_EmployeeProfileId",
            //    table: "JobApplication",
            //    column: "EmployeeProfileId",
            //    principalTable: "EmployeeProfile",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //column EmployeeProfileId doesn't exist in JobApplication entity as per commit 315f6df7
            //migrationBuilder.DropForeignKey(
            //    name: "FK_JobApplication_EmployeeProfile_EmployeeProfileId",
            //    table: "JobApplication");

            //column EmployeeProfileId doesn't exist in JobApplication entity as per commit 315f6df7
            //migrationBuilder.DropIndex(
            //    name: "IX_JobApplication_EmployeeProfileId",
            //    table: "JobApplication");

            //migrationBuilder.DropColumn(
            //    name: "EmployeeCod",
            //    table: "JobApplication");

            //column EmployeeProfileId doesn't exist in JobApplication entity as per commit 315f6df7
            //migrationBuilder.DropColumn(
            //    name: "EmployeeProfileId",
            //    table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "EmployeeEmail",
                table: "EmployeesJobVacancies");

            //migrationBuilder.AlterColumn<string>(
            //    name: "EmployeeId",
            //    table: "JobApplication",
            //    type: "nvarchar(max)",
            //    nullable: true,
            //    oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<bool>(
                name: "IsMatching",
                table: "JobApplication",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
