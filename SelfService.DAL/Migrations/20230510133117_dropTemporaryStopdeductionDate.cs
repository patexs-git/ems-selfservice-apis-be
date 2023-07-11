using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class dropTemporaryStopdeductionDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemporaryStopdeductionDate",
                table: "SavingDeductions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TemporaryStopdeductionDate",
                table: "SavingDeductions",
                type: "datetime2",
                nullable: true);
        }
    }
}
