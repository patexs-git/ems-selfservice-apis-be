using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RequestOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RequestOrder",
                table: "SavingDeductions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestOrder",
                table: "SavingDeductionActions",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestOrder",
                table: "SavingDeductions");

            migrationBuilder.DropColumn(
                name: "RequestOrder",
                table: "SavingDeductionActions");
        }
    }
}
