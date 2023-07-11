using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatePendingonCodesEMSExceptionalTransfer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("4b3a8f2a-7b73-47e6-830a-f135ce30f668"), "المدير العام لشركاء الأعمال", "HRBP GM", "EMSHRBusinessPartnerGM" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4b3a8f2a-7b73-47e6-830a-f135ce30f668"));
        }
    }
}
