using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SavingDeductionRefactor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SavingDeductions_Requests_LasActionRequestId",
                table: "SavingDeductions");

            migrationBuilder.DropIndex(
                name: "IX_SavingDeductions_LasActionRequestId",
                table: "SavingDeductions");

            migrationBuilder.DropColumn(
                name: "LasActionRequestId",
                table: "SavingDeductions");

            migrationBuilder.DropColumn(
                name: "LasActionUpdateDate",
                table: "SavingDeductions");

            migrationBuilder.AddColumn<Guid>(
                name: "LastActionRequestId",
                table: "SavingDeductions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActionUpdateDate",
                table: "SavingDeductions",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductions_LastActionRequestId",
                table: "SavingDeductions",
                column: "LastActionRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_SavingDeductions_Requests_LastActionRequestId",
                table: "SavingDeductions",
                column: "LastActionRequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SavingDeductions_Requests_LastActionRequestId",
                table: "SavingDeductions");

            migrationBuilder.DropIndex(
                name: "IX_SavingDeductions_LastActionRequestId",
                table: "SavingDeductions");

            migrationBuilder.DropColumn(
                name: "LastActionRequestId",
                table: "SavingDeductions");

            migrationBuilder.DropColumn(
                name: "LastActionUpdateDate",
                table: "SavingDeductions");

            migrationBuilder.AddColumn<Guid>(
                name: "LasActionRequestId",
                table: "SavingDeductions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LasActionUpdateDate",
                table: "SavingDeductions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductions_LasActionRequestId",
                table: "SavingDeductions",
                column: "LasActionRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_SavingDeductions_Requests_LasActionRequestId",
                table: "SavingDeductions",
                column: "LasActionRequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
