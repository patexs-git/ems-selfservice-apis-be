using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class update_pendingon_code_for_HCDeputyGovernor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"),
                column: "NameAr",
                value: "وكيل المحافظ لرأس المال البشري");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"),
                column: "NameAr",
                value: "نائب المحافظ لرأس المال البشري");
        }
    }
}
