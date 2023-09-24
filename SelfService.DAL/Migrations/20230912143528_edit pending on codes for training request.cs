using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editpendingoncodesfortrainingrequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("97e93135-1730-4e15-97ca-b292016ad0c5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أخصائي التعلم والتطوير", "Learning & Development Specialist" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bdc065e3-fe0a-4b52-a65b-2bc6f90fb6f9"),
                column: "NameAr",
                value: "مدير الإدارة");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("97e93135-1730-4e15-97ca-b292016ad0c5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اخصائي اكاديمية", "Academy Specialist" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bdc065e3-fe0a-4b52-a65b-2bc6f90fb6f9"),
                column: "NameAr",
                value: "مدير الاكاديمية");
        }
    }
}
