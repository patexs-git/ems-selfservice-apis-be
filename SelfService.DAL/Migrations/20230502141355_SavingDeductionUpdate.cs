using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SavingDeductionUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "LasActionRequestId",
                table: "SavingDeductions",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SavingDeductions_Requests_LasActionRequestId",
                table: "SavingDeductions");

            migrationBuilder.DropIndex(
                name: "IX_SavingDeductions_LasActionRequestId",
                table: "SavingDeductions");

            migrationBuilder.AlterColumn<string>(
                name: "LasActionRequestId",
                table: "SavingDeductions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldNullable: true);
        }
    }
}
