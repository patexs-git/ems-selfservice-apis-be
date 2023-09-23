using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class changeawtarpendingonname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cb24a4f9-ee8f-4dbe-9bf4-f749ee10cdaa"),
                column: "NameEn",
                value: "DPT");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cb24a4f9-ee8f-4dbe-9bf4-f749ee10cdaa"),
                column: "NameEn",
                value: "Deputy of Awtar");
        }
    }
}
