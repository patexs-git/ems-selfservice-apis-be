using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class changependingOncode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("11889bf0-f100-427d-a5a6-07029c8483bb"),
                column: "PendingOnCode",
                value: "CorporateCommunicationServices");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("11889bf0-f100-427d-a5a6-07029c8483bb"),
                column: "PendingOnCode",
                value: "CorporateCommunicationsServices");
        }
    }
}
