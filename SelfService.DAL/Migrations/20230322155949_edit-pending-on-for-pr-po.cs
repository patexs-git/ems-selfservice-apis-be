using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editpendingonforprpo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1b19dbb6-51d2-401e-85b7-afbcdcb8f0e8"),
                column: "PendingOnCode",
                value: "POApprover1");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("36100da9-8217-4469-9ef1-3768eb2f552c"),
                column: "PendingOnCode",
                value: "PRApprover1");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1b19dbb6-51d2-401e-85b7-afbcdcb8f0e8"),
                column: "PendingOnCode",
                value: "POApprover");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("36100da9-8217-4469-9ef1-3768eb2f552c"),
                column: "PendingOnCode",
                value: "PRApprover");
        }
    }
}
