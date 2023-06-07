using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddVisibilityIndexAlias : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_ServiceVisibilityManagement_ServiceId_VisibilityCode_VisibilityValue",
                table: "ServiceVisibilityManagement",
                newName: "VisibilityIndex");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "VisibilityIndex",
                table: "ServiceVisibilityManagement",
                newName: "IX_ServiceVisibilityManagement_ServiceId_VisibilityCode_VisibilityValue");
        }
    }
}
