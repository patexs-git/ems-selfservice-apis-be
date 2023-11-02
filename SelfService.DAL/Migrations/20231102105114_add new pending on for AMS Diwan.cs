using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingonforAMSDiwan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("9b433dfd-2a78-4dec-bd63-4e9ee939b50b"), "نائب المحافظ للعمليات", "Deputy Of Operations", "DeputyOfOperations" },
                    { new Guid("013a25ae-12b7-49b5-a5b4-fdb3fa36cb93"), "وكيل المحافظ للتحليل والمخاطر", "Deputy Of Analysis And Risk", "DeputyOfAnalysisAndRisk" },
                    { new Guid("93a4e848-f495-4050-8dca-6585cffa6d73"), "وكيل المحافظ التواصل المؤسسي والتوعية", "Deputy Of Corporate Communications And Awareness", "DeputyOfCorporateCommunicationsAndAwareness" },
                    { new Guid("865b1a8b-4229-451f-8beb-887462fdf8d8"), "وكيل المحافظ للشؤون المالية والإدارية", "Deputy Of Financial And Administrative Affairs", "DeputyOfFinancialAndAdministrativeAffairs" },
                    { new Guid("2ca92119-bddf-4766-9f56-4dfeb2f25024"), "نائب المحافظ للأنظمة التقنية والرقمنة", "Deputy Of Technical Systems And Digitization", "DeputyOfTechnicalSystemsAndDigitization" },
                    { new Guid("6d07e4bd-0269-453b-b32a-4942ffa693d9"), "وكيل المحافظ لرأس المال البشري", "Deputy Of Human Capital", "DeputyOfHumanCapital" },
                    { new Guid("b0aeb196-ec85-49ee-9111-95eea132919d"), "نائب المحافظ الشؤون القانونية والالتزام", "Deputy Of Legal Affairs And Compliance", "DeputyOfLegalAffairsAndCompliance" },
                    { new Guid("0a1b74de-7921-4adb-acd6-0a7f92e587b4"), "نائب المحافظ الاستراتيجية و التطوير", "Deputy Of Strategy And Development", "DeputyOfStrategyAndDevelopment" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("013a25ae-12b7-49b5-a5b4-fdb3fa36cb93"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0a1b74de-7921-4adb-acd6-0a7f92e587b4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2ca92119-bddf-4766-9f56-4dfeb2f25024"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d07e4bd-0269-453b-b32a-4942ffa693d9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("865b1a8b-4229-451f-8beb-887462fdf8d8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("93a4e848-f495-4050-8dca-6585cffa6d73"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9b433dfd-2a78-4dec-bd63-4e9ee939b50b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b0aeb196-ec85-49ee-9111-95eea132919d"));
        }
    }
}
