using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveIndexFromServiceVisibilityManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceVisibilityManagement_VisibilityManagement_VisibilityCode",
                table: "ServiceVisibilityManagement");

            migrationBuilder.DropIndex(
                name: "IX_ServiceVisibilityManagement_VisibilityCode",
                table: "ServiceVisibilityManagement");

            migrationBuilder.DropIndex(
                name: "VisibilityIndex",
                table: "ServiceVisibilityManagement");

            migrationBuilder.AlterColumn<string>(
                name: "VisibilityValue",
                table: "ServiceVisibilityManagement",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VisibilityCode",
                table: "ServiceVisibilityManagement",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "VisibilityManagementId",
                table: "ServiceVisibilityManagement",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVisibilityManagement_ServiceId",
                table: "ServiceVisibilityManagement",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVisibilityManagement_VisibilityManagementId",
                table: "ServiceVisibilityManagement",
                column: "VisibilityManagementId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceVisibilityManagement_VisibilityManagement_VisibilityManagementId",
                table: "ServiceVisibilityManagement",
                column: "VisibilityManagementId",
                principalTable: "VisibilityManagement",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceVisibilityManagement_VisibilityManagement_VisibilityManagementId",
                table: "ServiceVisibilityManagement");

            migrationBuilder.DropIndex(
                name: "IX_ServiceVisibilityManagement_ServiceId",
                table: "ServiceVisibilityManagement");

            migrationBuilder.DropIndex(
                name: "IX_ServiceVisibilityManagement_VisibilityManagementId",
                table: "ServiceVisibilityManagement");

            migrationBuilder.DropColumn(
                name: "VisibilityManagementId",
                table: "ServiceVisibilityManagement");

            migrationBuilder.AlterColumn<string>(
                name: "VisibilityValue",
                table: "ServiceVisibilityManagement",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VisibilityCode",
                table: "ServiceVisibilityManagement",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVisibilityManagement_VisibilityCode",
                table: "ServiceVisibilityManagement",
                column: "VisibilityCode");

            migrationBuilder.CreateIndex(
                name: "VisibilityIndex",
                table: "ServiceVisibilityManagement",
                columns: new[] { "ServiceId", "VisibilityCode", "VisibilityValue" },
                unique: true,
                filter: "[VisibilityCode] IS NOT NULL AND [VisibilityValue] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceVisibilityManagement_VisibilityManagement_VisibilityCode",
                table: "ServiceVisibilityManagement",
                column: "VisibilityCode",
                principalTable: "VisibilityManagement",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
