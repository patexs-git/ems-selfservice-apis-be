using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddIsLocalActionToSeedActions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                column: "IsLocalAction",
                value: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                column: "IsLocalAction",
                value: false);
        }
    }
}
