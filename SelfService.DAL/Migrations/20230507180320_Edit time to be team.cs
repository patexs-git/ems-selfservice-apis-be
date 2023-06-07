using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Edittimetobeteam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd1a53ee-5053-458e-a631-6b5326783a58"),
                columns: new[] { "NameEn", "PendingOnCode" },
                values: new object[] { "End service team", "EndServiceTeam" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd1a53ee-5053-458e-a631-6b5326783a58"),
                columns: new[] { "NameEn", "PendingOnCode" },
                values: new object[] { "End service time", "EndServiceTime" });
        }
    }
}
