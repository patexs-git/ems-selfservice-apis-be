using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class GSTCAPPRequestspendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0a1b74de-7921-4adb-acd6-0a7f92e587b5"), "مراجعة الالتزام", "Commitment Review", "GSTCAPPRequests" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0a1b74de-7921-4adb-acd6-0a7f92e587b5"));
        }
    }
}
