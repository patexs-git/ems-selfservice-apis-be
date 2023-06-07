using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addPartiallyCompletedstatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "Id", "NameAr", "NameEn", "ParentId", "StatusCode", "StatusColor" },
                values: new object[] { 20, "Partially Completed", "Partially Completed", null, "PARTIALLY_COMPLETED", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
