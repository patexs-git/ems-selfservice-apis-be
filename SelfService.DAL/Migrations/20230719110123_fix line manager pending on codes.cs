using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class fixlinemanagerpendingoncodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cfbc592b-0074-4753-9b0b-1df2ffd55b9e"),
                column: "PendingOnCode",
                value: "SeconedManager");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cfbc592b-0074-4753-9b0b-1df2ffd55b9e"),
                column: "PendingOnCode",
                value: "LineManager");
        }
    }
}
