using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class BlackListVisibility : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "VisibilityManagement",
                columns: new[] { "Id", "NameAr", "NameEn" },
                values: new object[] { "BlackList", "قائمة المحظورين", "Black List" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "BlackList");
        }
    }
}
