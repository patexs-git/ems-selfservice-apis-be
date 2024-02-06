using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddUnitPool : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("ab69c944-d9ac-4d85-8b21-18b954e4e200"), "قطاع الشئون الأمنية", "Security Affairs", "SecurityAffairUnit" },
                    { new Guid("ca459cf9-da46-4e1f-8224-1e338a5f7c46"), "قطاع الشئون القانونية والإلتزام", "Legal & Enforcement", "LegalEnforcementUnit" },
                    { new Guid("804d0485-b865-4703-a4cd-3bf1a060ded1"), "قطاع الشئون الأمنية", "Risk & Analytics", "RistAndAnalyticsUnit" },
                    { new Guid("90768f4e-2e6a-4950-89d2-4dcb55625fb1"), "قطاع العمليات", "Operations", "OperationsUnit" },
                    { new Guid("a307c607-e211-4987-a7bc-31921f9deb7d"), "قطاع الأنظمة التقنية والرقمنه", "IT & Digitization", "ItDigitizationUnit" },
                    { new Guid("026132dd-8a5c-4ae0-b074-d08156c7b849"), "وكالة الشئون الهندسية", "Engineering Affairs", "EngineeringAffairsUnit" },
                    { new Guid("dc7ec85d-29f8-47ab-a2b5-5a488912baff"), "وكالة البحوث والإستشارات الزكوية", "Resaerch & Zatca Advisory", "ResearchAnZatcaAdvisoryUnit" },
                    { new Guid("50e160f1-1757-4e66-9636-f196ce849315"), "وكالة رأس المال البشري", "Human Capital", "HumanCapitalUnit" },
                    { new Guid("699aec8d-bf0d-4047-b56c-c5c2f1cc8042"), "وكالة الشئون المالية والإدارية", "Finance & Administration", "FinanceAndAdministrationUnit" },
                    { new Guid("4d8a3cb6-9374-4a69-9710-94d972c85c21"), "وكالة التواصل المؤسسي و التوعية", "Corporate Communications & awareness", "CorporateCommunicationsAndawarenessUnit" },
                    { new Guid("e8986a2c-d0ac-4500-936e-2f4d5c1c4068"), "قطاع الإستراتيجية وتيسير التجارة", "Strategy And Trade Facilitation", "StrategyAndTradeFacilitationUnit" },
                    { new Guid("d3c7fa93-4c75-4cbf-a79a-eec646eff5a8"), "التواصل المؤسسي", "Communication department", "Communicationdepartment" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("026132dd-8a5c-4ae0-b074-d08156c7b849"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4d8a3cb6-9374-4a69-9710-94d972c85c21"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("50e160f1-1757-4e66-9636-f196ce849315"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("699aec8d-bf0d-4047-b56c-c5c2f1cc8042"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("804d0485-b865-4703-a4cd-3bf1a060ded1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("90768f4e-2e6a-4950-89d2-4dcb55625fb1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a307c607-e211-4987-a7bc-31921f9deb7d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ab69c944-d9ac-4d85-8b21-18b954e4e200"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ca459cf9-da46-4e1f-8224-1e338a5f7c46"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d3c7fa93-4c75-4cbf-a79a-eec646eff5a8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dc7ec85d-29f8-47ab-a2b5-5a488912baff"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e8986a2c-d0ac-4500-936e-2f4d5c1c4068"));
        }
    }
}
