using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class tempStopReminderDates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TempStopEndFirstReminder",
                table: "SavingDeductionActions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TempStopEndSecondReminder",
                table: "SavingDeductionActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TempStopEndFirstReminder",
                table: "SavingDeductionActions");

            migrationBuilder.DropColumn(
                name: "TempStopEndSecondReminder",
                table: "SavingDeductionActions");
        }
    }
}
