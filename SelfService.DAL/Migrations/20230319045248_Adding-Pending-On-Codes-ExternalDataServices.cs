using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddingPendingOnCodesExternalDataServices : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"),
                column: "NameEn",
                value: "Deputy Governor of Human Capital");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("e0bfe794-4762-44ad-8212-f51933fea146"), "مسؤول البيانات", "Data Officer", "DataOfficer" },
                    { new Guid("373a52a3-121b-46e8-8612-b801e1f6c4c3"), "مالك البيانات", "Data Owner", "DataOwner" },
                    { new Guid("48ee75d2-5720-494b-ae67-c986b5e2ef65"), "تحليلات متقدمة", "Advanced Analytics", "AdvancedAnalytics" },
                    { new Guid("cea0cb15-cc0b-40dc-812d-fef45e9ebe02"), "قسم قانوني", "Legal Department", "LegalDepartment" },
                    { new Guid("badd32ec-e295-45e5-936c-14aedcf9c9d0"), "الشراكات الاستراتيجية", "Strategic Partnerships", "StrategicPartnerships" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("373a52a3-121b-46e8-8612-b801e1f6c4c3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48ee75d2-5720-494b-ae67-c986b5e2ef65"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("badd32ec-e295-45e5-936c-14aedcf9c9d0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cea0cb15-cc0b-40dc-812d-fef45e9ebe02"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e0bfe794-4762-44ad-8212-f51933fea146"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"),
                column: "NameEn",
                value: "Human Capital Deputy Governor");
        }
    }
}
