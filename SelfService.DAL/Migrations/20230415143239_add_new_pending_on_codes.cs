using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class add_new_pending_on_codes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("72995b9d-2c8d-4cf1-9a47-4d88f34eacb9"), "فريق تخطيط القوى العاملة", "OD Team", "ODTeam" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("04bbbbdf-69e5-43db-a859-020576c901d3"), "مدير ادارة تخطيط القوى العاملة", "OD Director", "ODDirector" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("04bbbbdf-69e5-43db-a859-020576c901d3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("72995b9d-2c8d-4cf1-9a47-4d88f34eacb9"));
        }
    }
}
