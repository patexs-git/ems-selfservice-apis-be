using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class removeTemporaryStopdeductionDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemporaryStopdeductionDate",
                table: "SavingDeductionActions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TemporaryStopdeductionDate",
                table: "SavingDeductionActions",
                type: "datetime2",
                nullable: true);
        }
    }
}
