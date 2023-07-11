using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatePendingOnCodesExceptionalTransfer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6677"), "المدير العام لشركاء الأعمال", "HRBP GM", "HRBPGM" },
                    { new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6678"), "وكيل المحافظ للقطاع الحالي", "Deputy Governor of Current Sector", "CurrentDeputyViceGov" },
                    { new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6679"), "وكيل المحافظ للقطاع الجديد", "Deputy Governor of New Sector", "FutureDeputyViceGov" },
                    { new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6688"), "وكيل المحافظ لرأس المال البشري", "Deputy Governor of HC", "DeputyGovHC" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6677"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6678"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6679"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4b3a8f2a-7b73-47e6-830a-f15ce30f6688"));
        }
    }
}
