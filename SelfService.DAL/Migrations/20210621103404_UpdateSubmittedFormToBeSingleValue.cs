using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateSubmittedFormToBeSingleValue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RequestSubmittedForms_RequestId",
                table: "RequestSubmittedForms");

            migrationBuilder.CreateIndex(
                name: "IX_RequestSubmittedForms_RequestId",
                table: "RequestSubmittedForms",
                column: "RequestId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RequestSubmittedForms_RequestId",
                table: "RequestSubmittedForms");

            migrationBuilder.CreateIndex(
                name: "IX_RequestSubmittedForms_RequestId",
                table: "RequestSubmittedForms",
                column: "RequestId");
        }
    }
}
