using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class fixpendingonnames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3c8bb7da-a170-4248-8995-f150d1c2f8db"),
                column: "NameAr",
                value: "مدير تطوير وتحسين الأعمال");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3e114a66-9d3a-4afd-9783-1ce7b5fa2981"),
                column: "NameAr",
                value: "مشرف تطوير وتحسين الأعمال");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9e2aaaff-d927-4865-866c-bae4654b8f6d"),
                column: "NameAr",
                value: "فريق تطوير وتحسين الأعمال");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3c8bb7da-a170-4248-8995-f150d1c2f8db"),
                column: "NameAr",
                value: "Business Dev And Improvement Director");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3e114a66-9d3a-4afd-9783-1ce7b5fa2981"),
                column: "NameAr",
                value: "Business Dev And Improvement Supervisor");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9e2aaaff-d927-4865-866c-bae4654b8f6d"),
                column: "NameAr",
                value: "Business Dev And Improvement Team");
        }
    }
}
