using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateEMSGMTalentManagementAndPerformanceRequestPendingOnLocalization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"),
                column: "NameEn",
                value: "GM of Talent and Performance");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"),
                column: "NameEn",
                value: "GM of Talent & Performance");
        }
    }
}
