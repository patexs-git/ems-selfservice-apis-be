using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSTrasnferProcessMissingPendingOnsFutureManager : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("7ca77705-1a78-4cc5-b642-b2a64134262b"), "1 المدير المباشر المستقبلي", "Future Line Manager 1", "EMSFutureManagerGMBUN1" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("1284dedf-a353-4bd0-b339-8a85dd7c8e43"), "2 المدير المباشر المستقبلي", "Future Line Manager 2", "EMSFutureManagerGMBUN2" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("f675e760-cf8f-4404-ae52-aa181032a79e"), "3 المدير المباشر المستقبلي", "Future Line Manager 3", "EMSFutureManagerGMBUN3" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1284dedf-a353-4bd0-b339-8a85dd7c8e43"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ca77705-1a78-4cc5-b642-b2a64134262b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f675e760-cf8f-4404-ae52-aa181032a79e"));
        }
    }
}
