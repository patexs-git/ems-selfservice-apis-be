using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addDeputyOfHumanCapitalAndChairmanOfCommitteePendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("27a30b3c-7fe7-4d70-975f-e37943320372"), "عضو اللجنة", "Committee", "Committee" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("e0a72bb8-bf7d-4e2e-8dba-d892b65c8936"), "رئيس اللجنة", "Chairman of the Committee", "ChairmanOfCommittee" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("27a30b3c-7fe7-4d70-975f-e37943320372"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e0a72bb8-bf7d-4e2e-8dba-d892b65c8936"));
        }
    }
}
