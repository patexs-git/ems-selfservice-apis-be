using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editexternaldatasharingpendingons : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("373a52a3-121b-46e8-8612-b801e1f6c4c3"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مالك البيانات", "Data Owner" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48ee75d2-5720-494b-ae67-c986b5e2ef65"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "ذكاء الأعمال", "Business intelligence" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("badd32ec-e295-45e5-936c-14aedcf9c9d0"),
                column: "NameAr",
                value: "استراتيجية الشراكات");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e0bfe794-4762-44ad-8212-f51933fea146"),
                column: "NameEn",
                value: "Data management Office");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("373a52a3-121b-46e8-8612-b801e1f6c4c3"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مالك البيانات المعين", "Assigned Data Owner" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48ee75d2-5720-494b-ae67-c986b5e2ef65"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "التحليلات المتقدمة", "Advanced Analytics" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("badd32ec-e295-45e5-936c-14aedcf9c9d0"),
                column: "NameAr",
                value: "الشراكات الاستراتيجية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e0bfe794-4762-44ad-8212-f51933fea146"),
                column: "NameEn",
                value: "Data office");
        }
    }
}
