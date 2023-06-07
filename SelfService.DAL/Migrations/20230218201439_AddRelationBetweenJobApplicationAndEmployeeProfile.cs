using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace SelfService.DAL.Migrations
{
    public partial class AddRelationBetweenJobApplicationAndEmployeeProfile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "JobApplication");

            //migrationBuilder.DropColumn(
            //    name: "IsMatching",
            //    table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "JobApplication");

            //migrationBuilder.AlterColumn<Guid>(
            //    name: "EmployeeId",
            //    table: "JobApplication",
            //    nullable: false,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)",
            //    oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeCode",
                table: "JobApplication",
                nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "EmployeeEmail",
            //    table: "EmployeesJobVacancies",
            //    nullable: true);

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_JobApplication_EmployeeProfile_EmployeeId",
            //    table: "JobApplication");

            //migrationBuilder.DropIndex(
            //    name: "IX_JobApplication_EmployeeId",
            //    table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "EmployeeCode",
                table: "JobApplication");

            //migrationBuilder.DropColumn(
            //    name: "EmployeeEmail",
            //    table: "EmployeesJobVacancies");

            //migrationBuilder.AlterColumn<string>(
            //    name: "EmployeeId",
            //    table: "JobApplication",
            //    type: "nvarchar(max)",
            //    nullable: true,
            //    oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            //migrationBuilder.AddColumn<bool>(
            //    name: "IsMatching",
            //    table: "JobApplication",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
