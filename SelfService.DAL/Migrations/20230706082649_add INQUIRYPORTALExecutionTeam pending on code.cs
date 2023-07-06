using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addINQUIRYPORTALExecutionTeampendingoncode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("d840b154-6692-411a-b862-9df3b23e928a"), "استفسار فريق التنفيذ في البوابة", "INQUIRY PORTAL EXECITION TEAM", "INQUIRYPORTALExecutionTeam" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d840b154-6692-411a-b862-9df3b23e928a"));
        }
    }
}
