using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class add_new_pendingonCodes_for_ServiceCreation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a8c4f8b4-123d-483d-a17c-95abfd781f26"), "Production (Level2)", "Production (Level2)", "ProdLevel2" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("ceac809b-ca14-4087-82c5-0275744fa847"), "Non Production (Level2)", "Non Production (Level2)", "NonProdLevel2" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a8c4f8b4-123d-483d-a17c-95abfd781f26"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ceac809b-ca14-4087-82c5-0275744fa847"));
        }
    }
}
