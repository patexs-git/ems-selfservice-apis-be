using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class mergestgsharedbranch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SavingDeductions_RequestId",
                table: "SavingDeductions");

            migrationBuilder.DropIndex(
                name: "IX_SavingDeductionActions_RequestId",
                table: "SavingDeductionActions");

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductions_RequestId",
                table: "SavingDeductions",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductionActions_RequestId",
                table: "SavingDeductionActions",
                column: "RequestId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SavingDeductions_RequestId",
                table: "SavingDeductions");

            migrationBuilder.DropIndex(
                name: "IX_SavingDeductionActions_RequestId",
                table: "SavingDeductionActions");

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductions_RequestId",
                table: "SavingDeductions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductionActions_RequestId",
                table: "SavingDeductionActions",
                column: "RequestId");
        }
    }
}
