using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSTransferProcesPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("68d4fc1a-8c61-4b60-b4e4-765dbb534317"), " المدير الحالي", "Current Manager", "EMSCurrentManager" },
                    { new Guid("e87a4ef2-f141-4db9-925d-32d8f838a2df"), "المدير الثاني (الحالي)", "Second Manager (Current)", "EMSSecondManager" },
                    { new Guid("de838741-44d9-44bd-aa39-80e6c2e681cb"), "فريق تخطيط القوى العاملة", "OD Team", "EMSODTeam" },
                    { new Guid("ce2f82e8-1f1f-4c07-9174-6ba95f620057"), "مدير ادارة تخطيط القوى العاملة", "OD Director", "EMSODDirector" },
                    { new Guid("d7aebd7d-c0b7-4ed0-b123-e52f624306b0"), "مدير إدارة شركاء الأعمال", "HRBP Director", "EMSHRBusinessPartnerDirector" },
                    { new Guid("44c46ad7-3279-4e2f-8199-d14ffd9c0439"), " المدير الجديد - مدير عام الإدارة الجديدة", "Future Manager - GM Future BU", "EMSFutureManagerGMBU" },
                    { new Guid("e0c9da67-993f-4fe6-b8f7-29b6277b16b6"), "مدير إدارة التعويضات", "Compensation director", "EMSCompensationDirector" },
                    { new Guid("03248026-8edd-4794-ab07-b9929be63c0a"), "وكيل المحافظ للقطاع الحالي", "Deputy Governor of Current Sector", "EMSDeputyGovernerCurrentSector" },
                    { new Guid("02bc4e52-6448-4a03-9e11-4a201d604750"), "وكيل المحافظ للقطاع الجديد", "Deputy Governor of New Sector", "EMSDeputyGovernerFutureSector" },
                    { new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6676"), "المحافظ", "Governor", "EMSGoverner" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("02bc4e52-6448-4a03-9e11-4a201d604750"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("03248026-8edd-4794-ab07-b9929be63c0a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("44c46ad7-3279-4e2f-8199-d14ffd9c0439"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6676"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("68d4fc1a-8c61-4b60-b4e4-765dbb534317"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ce2f82e8-1f1f-4c07-9174-6ba95f620057"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d7aebd7d-c0b7-4ed0-b123-e52f624306b0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("de838741-44d9-44bd-aa39-80e6c2e681cb"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e0c9da67-993f-4fe6-b8f7-29b6277b16b6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e87a4ef2-f141-4db9-925d-32d8f838a2df"));
        }
    }
}
