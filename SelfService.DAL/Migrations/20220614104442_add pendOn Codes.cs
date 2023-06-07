using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("59fd399d-080d-4393-81dd-8019624c21bf"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a5db70be-8d9d-4e9e-bf94-660507418087"));

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("43b4f451-12bd-48e8-a34a-27811543266b"), "شركاء الأعمال", "HRBP Team", "HRBPTeam" },
                    { new Guid("971c8fd7-d40f-4ae3-bab5-539ddd952ded"), "نائب محافظ الكيان المنقول", "Deputy Governor of Transferred Entity", "DeputyGovernorOfTransEntity" },
                    { new Guid("eee06c20-2745-4ec4-ab00-7bc1ae03b6af"), "فريق عمليات رأس المال البشري", "HC Operation Team", "HCOperationTeam" },
                    { new Guid("ac8c09c5-d56a-414f-9cb7-c7a220d516a6"), "الإدارة العامة للبيانات والتحليل", "General Department of Data and Analysis", "GeneralDepartmentDataAnalysis" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("43b4f451-12bd-48e8-a34a-27811543266b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("971c8fd7-d40f-4ae3-bab5-539ddd952ded"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ac8c09c5-d56a-414f-9cb7-c7a220d516a6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eee06c20-2745-4ec4-ab00-7bc1ae03b6af"));

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a5db70be-8d9d-4e9e-bf94-660507418087"), "الامتثال للشؤون القانونية", "Legal Affairs Compliance", "LegalAffairsCompliance" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("59fd399d-080d-4393-81dd-8019624c21bf"), "وكالة رأس المال البشري", "Human Capital Agency", "HumanCapitalAgency" });
        }
    }
}
