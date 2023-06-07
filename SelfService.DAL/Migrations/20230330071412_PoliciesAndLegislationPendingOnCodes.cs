using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class PoliciesAndLegislationPendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("617b24a4-587f-474c-8885-359a83f7a2a8"), "مدير السياسة الضريبية والشؤون التشريعية", "Tax Policy And Legislation Affairs Director", "TaxPolicyAndLegislationAffairsDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("469a758a-95c5-4c07-bed0-49fe8eab1ac0"), "باحث السياسة والتشريع", "Policy And Legislation Researcher", "PolicyAndLegislationResearcher" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("469a758a-95c5-4c07-bed0-49fe8eab1ac0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("617b24a4-587f-474c-8885-359a83f7a2a8"));
        }
    }
}
