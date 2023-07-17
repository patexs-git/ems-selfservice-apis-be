using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class update_pendingoncode_for_endofservice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f030864a-3a04-4109-860e-9ffd17428d9b"),
                column: "NameEn",
                value: "HR Business Partner");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f030864a-3a04-4109-860e-9ffd17428d9b"),
                column: "NameEn",
                value: "Assigned HR Business Partner");
        }
    }
}
