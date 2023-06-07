using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeHRPendingNameAr : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("23b1deec-a297-4a91-9b72-ebdcc217490e"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("34cc6c81-84d4-4959-a201-1f6d986e3e4e"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3cdc61fd-a2fe-43b3-9865-3490ea2aede9"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("409a3ac5-8187-4f16-8bed-67f575bbf351"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("47e921dc-e233-42b5-8795-bced09195243"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5ca9b685-1c79-4b3d-a4c8-a51df1f5f8af"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bd353ab2-6773-4c94-baa3-72e07ce17ee8"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cac525be-9f82-471f-a115-f07faf801571"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1bfd01b-ec37-4548-9fab-6b7bb91f80e2"),
                column: "NameAr",
                value: "فريق خدمات رأس المال البشري");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("23b1deec-a297-4a91-9b72-ebdcc217490e"),
                column: "NameAr",
                value: "فريق الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("34cc6c81-84d4-4959-a201-1f6d986e3e4e"),
                column: "NameAr",
                value: "فريق الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3cdc61fd-a2fe-43b3-9865-3490ea2aede9"),
                column: "NameAr",
                value: "فريق الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("409a3ac5-8187-4f16-8bed-67f575bbf351"),
                column: "NameAr",
                value: "فريق الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("47e921dc-e233-42b5-8795-bced09195243"),
                column: "NameAr",
                value: "فريق الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5ca9b685-1c79-4b3d-a4c8-a51df1f5f8af"),
                column: "NameAr",
                value: "فريق الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bd353ab2-6773-4c94-baa3-72e07ce17ee8"),
                column: "NameAr",
                value: "فريق الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cac525be-9f82-471f-a115-f07faf801571"),
                column: "NameAr",
                value: "فريق الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1bfd01b-ec37-4548-9fab-6b7bb91f80e2"),
                column: "NameAr",
                value: "فريق الموارد البشرية");
        }
    }
}
