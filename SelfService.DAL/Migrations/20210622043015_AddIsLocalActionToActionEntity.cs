using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddIsLocalActionToActionEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLocalAction",
                table: "Actions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "Id", "NameAr", "NameEn", "ParentId", "StatusCode", "StatusColor" },
                values: new object[] { 14, "تم إعادته", "Sent Back", null, "SENT_BACK", "ORANGE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DropColumn(
                name: "IsLocalAction",
                table: "Actions");
        }
    }
}
