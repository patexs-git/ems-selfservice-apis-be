using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class safetyandsecuritypemdingon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("22e9dcd6-6ed6-4c54-8543-a56031bcff44"), " إدارة الأمن والسلامة", "Safety and Security nam", "SafetyAndSecurity" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("22e9dcd6-6ed6-4c54-8543-a56031bcff44"));
        }
    }
}
