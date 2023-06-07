using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatependingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0bb7c803-dc8b-4999-9f7d-420c1d30edc4"),
                column: "PendingOnCode",
                value: "Archive");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1e16688-40cc-48b6-85e0-f332fb51e4c2"),
                column: "PendingOnCode",
                value: "Treasury");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0bb7c803-dc8b-4999-9f7d-420c1d30edc4"),
                column: "PendingOnCode",
                value: "ArchivePool");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1e16688-40cc-48b6-85e0-f332fb51e4c2"),
                column: "PendingOnCode",
                value: "TreasuryPool");
        }
    }
}
