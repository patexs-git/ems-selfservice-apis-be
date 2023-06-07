using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class TaxPolicyAndLegislationupdates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("469a758a-95c5-4c07-bed0-49fe8eab1ac0"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "باحث سياسات وتشريعات", "Policy and legislation Researcher" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("617b24a4-587f-474c-8885-359a83f7a2a8"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير إدارة التشريعات والسياسات الضريبية", "Tax policy & legislative Affairs Director" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("469a758a-95c5-4c07-bed0-49fe8eab1ac0"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "باحث السياسة والتشريع", "Policy And Legislation Researcher" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("617b24a4-587f-474c-8885-359a83f7a2a8"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير السياسة الضريبية والشؤون التشريعية", "Tax Policy And Legislation Affairs Director" });
        }
    }
}
