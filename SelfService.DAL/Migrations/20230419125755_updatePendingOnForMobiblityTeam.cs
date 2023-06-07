using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatePendingOnForMobiblityTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8e492ca6-9616-4984-9746-1d526f3cfe8a"),
                column: "NameEn",
                value: "Mobility Team");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8e492ca6-9616-4984-9746-1d526f3cfe8a"),
                column: "NameEn",
                value: "Compensation Team");
        }
    }
}
