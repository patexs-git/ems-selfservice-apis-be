using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdatePendingOnCode_for_accessManagement_DIDExecutionTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("745aaca4-97b5-4231-8815-3eb3f3365213"),
                column: "NameAr",
                value: "فريق تنفيذ معلومات البيان الجمركي");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("745aaca4-97b5-4231-8815-3eb3f3365213"),
                column: "NameAr",
                value: "فريق التنفيذ");
        }
    }
}
