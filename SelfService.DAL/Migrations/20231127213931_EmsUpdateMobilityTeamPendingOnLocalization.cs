using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EmsUpdateMobilityTeamPendingOnLocalization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8e492ca6-9616-4984-9746-1d526f3cfe8a"),
                column: "NameEn",
                value: "Mobility Specialist");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ea094b94-d446-41fd-84ba-c6c9512103d1"),
                column: "NameEn",
                value: "Mobility Specialist");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8e492ca6-9616-4984-9746-1d526f3cfe8a"),
                column: "NameEn",
                value: "Mobility Team");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ea094b94-d446-41fd-84ba-c6c9512103d1"),
                column: "NameEn",
                value: "Mobility Team");
        }
    }
}
