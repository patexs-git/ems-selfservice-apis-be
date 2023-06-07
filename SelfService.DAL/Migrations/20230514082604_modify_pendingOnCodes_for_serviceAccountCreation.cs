using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class modify_pendingOnCodes_for_serviceAccountCreation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a8c4f8b4-123d-483d-a17c-95abfd781f26"),
                column: "NameAr",
                value: "مستوى البيئة الحية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ceac809b-ca14-4087-82c5-0275744fa847"),
                column: "NameAr",
                value: "مستوى البيئة التجريبية");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a8c4f8b4-123d-483d-a17c-95abfd781f26"),
                column: "NameAr",
                value: "Production (Level2)");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ceac809b-ca14-4087-82c5-0275744fa847"),
                column: "NameAr",
                value: "Non Production (Level2)");
        }
    }
}
