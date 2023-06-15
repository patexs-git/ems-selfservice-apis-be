using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class FixPendingOnArEn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8d5f1922-80e7-4cba-b905-febb732c9242"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير العام لشركاء الأعمال لرأس المال البشري", "Human Capital Business Partner GM" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8d5f1922-80e7-4cba-b905-febb732c9242"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "Human Capital Business Partner GM", "المدير العام لشركاء الأعمال لرأس المال البشري" });
        }
    }
}
