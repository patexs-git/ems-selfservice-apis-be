using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingoncodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("3c8bb7da-a170-4248-8995-f150d1c2f8db"), "Business Dev And Improvement Director", "Business Dev And Improvement Director", "BusinessDevAndImprovementDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("3e114a66-9d3a-4afd-9783-1ce7b5fa2981"), "Business Dev And Improvement Supervisor", "Business Dev And Improvement Supervisor", "BusinessDevAndImprovementSupervisor" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("9e2aaaff-d927-4865-866c-bae4654b8f6d"), "Business Dev And Improvement Team", "Business Dev And Improvement Team", "BusinessDevAndImprovementTeam" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3c8bb7da-a170-4248-8995-f150d1c2f8db"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3e114a66-9d3a-4afd-9783-1ce7b5fa2981"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9e2aaaff-d927-4865-866c-bae4654b8f6d"));
        }
    }
}
