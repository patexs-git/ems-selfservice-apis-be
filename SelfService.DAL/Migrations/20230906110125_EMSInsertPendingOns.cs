using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSInsertPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.InsertData(
            //    table: "RequestPendingOns",
            //    columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
            //    values: new object[] { new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"), "GM of Talent & Performance", "GM of Talent & Performance", "EMSGMTalentManagementAndPerformance" });

            //migrationBuilder.InsertData(
            //    table: "RequestPendingOns",
            //    columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
            //    values: new object[] { new Guid("6153118e-33f3-456a-8bdd-210d506c754d"), "Deputy Governor HR", "Deputy Governor HR", "EMSDeputyGovernorHR" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DeleteData(
            //    table: "RequestPendingOns",
            //    keyColumn: "Id",
            //    keyValue: new Guid("6153118e-33f3-456a-8bdd-210d506c754d"));

            //migrationBuilder.DeleteData(
            //    table: "RequestPendingOns",
            //    keyColumn: "Id",
            //    keyValue: new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"));
        }
    }
}
