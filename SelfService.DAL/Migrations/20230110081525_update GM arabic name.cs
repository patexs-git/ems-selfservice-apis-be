using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateGMarabicname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5b60c169-cf73-4ba2-8fff-e68cdb2d07f3"),
                column: "NameAr",
                value: "المدير العام");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5b60c169-cf73-4ba2-8fff-e68cdb2d07f3"),
                column: "NameAr",
                value: "مدير عام");
        }
    }
}
