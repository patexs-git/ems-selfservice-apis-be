using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateSendBackAction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                column: "ActionCode",
                value: "SENDBACK");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                column: "ActionCode",
                value: "SENT_BACK");
        }
    }
}
