using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnNewValues : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a5db70be-8d9d-4e9e-bf94-660507418087"), "الامتثال للشؤون القانونية", "Legal Affairs Compliance", "LegalAffairsCompliance" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("59fd399d-080d-4393-81dd-8019624c21bf"), "وكالة رأس المال البشري", "Human Capital Agency", "HumanCapitalAgency" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("59fd399d-080d-4393-81dd-8019624c21bf"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a5db70be-8d9d-4e9e-bf94-660507418087"));
        }
    }
}
