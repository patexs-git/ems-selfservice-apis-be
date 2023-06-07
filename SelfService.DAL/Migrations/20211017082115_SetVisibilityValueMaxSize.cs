using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SetVisibilityValueMaxSize : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "VisibilityIndex",
                table: "ServiceVisibilityManagement");

            migrationBuilder.AlterColumn<string>(
                name: "VisibilityValue",
                table: "ServiceVisibilityManagement",
                type: "nvarchar(MAX)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVisibilityManagement_ServiceId",
                table: "ServiceVisibilityManagement",
                column: "ServiceId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ServiceVisibilityManagement_ServiceId",
                table: "ServiceVisibilityManagement");

            migrationBuilder.AlterColumn<string>(
                name: "VisibilityValue",
                table: "ServiceVisibilityManagement",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(MAX)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "VisibilityIndex",
                table: "ServiceVisibilityManagement",
                columns: new[] { "ServiceId", "VisibilityCode", "VisibilityValue" },
                unique: true,
                filter: "[VisibilityCode] IS NOT NULL AND [VisibilityValue] IS NOT NULL");
        }
    }
}
