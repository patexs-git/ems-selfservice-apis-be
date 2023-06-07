using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updaterequestscheduler : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubmittedProvisionServiceJson",
                table: "Requests",
                nullable: true);

            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "Id", "NameAr", "NameEn", "ParentId", "StatusCode", "StatusColor" },
                values: new object[] { 15, "تم إعادت إرساله", "Re-Submited", null, "RESUBMITED", "ORANGE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DropColumn(
                name: "SubmittedProvisionServiceJson",
                table: "Requests");
        }
    }
}
