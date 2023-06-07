using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRequestPendingOnSeed_GCTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("05883fab-5ead-47ee-8c56-9ee8b9d3de65"), "الفريق", "GC Team", "GCTeam" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("2cb1e77f-250b-4355-b87b-9c66b6c75298"), "مدير الامتثال", "GC Compliance Director", "GCComplianceDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0de5a07b-7477-4563-a130-4bcfc2c6a331"), "المدير العام", "GC General Manager", "GCGeneralManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("05883fab-5ead-47ee-8c56-9ee8b9d3de65"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0de5a07b-7477-4563-a130-4bcfc2c6a331"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2cb1e77f-250b-4355-b87b-9c66b6c75298"));
        }
    }
}
