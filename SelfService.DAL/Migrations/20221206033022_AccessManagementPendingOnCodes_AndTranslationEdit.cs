using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AccessManagementPendingOnCodes_AndTranslationEdit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0ff9ab29-b9ae-4550-b012-d10c5757ffc5"),
                column: "NameAr",
                value: "إدارة المحتوى والهوية والترجمة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("659aaaff-b53a-4283-b1f9-1f618f502336"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير إدارة الترجمة", "Translation Management Director" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f07cd37d-b0d2-42a7-9959-5b8859f6c7ec"),
                column: "NameAr",
                value: "أخصائي ترجمة");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("e9e8f51a-3e69-44b1-989d-06b4b8928bc5"), "فريق إدارة الوصول", "Access Management", "AccessManagement" },
                    { new Guid("fec12e98-1122-4bc2-bceb-2e45934d91e7"), "فريق الأمن السيبرانى", "Cyber Security", "CyberSecurity" },
                    { new Guid("1f116480-f475-4055-8f3a-17282bb12b57"), "المالك التقنى للتطبيق", "IT Application Owner", "ITApplicationOwner" },
                    { new Guid("848c796b-bede-4503-9760-0800ca11a9f9"), "فريق التنفيذ", "Execution Team", "ExecutionTeam" },
                    { new Guid("0b0cacf9-32f3-473f-93e1-894b36f76660"), "صاحب التطبيق", "Business Application Owner", "BusinessApplicationOwner" },
                    { new Guid("fadabdab-032f-4bc3-a6d5-afc7beae7a65"), "صاحب التطبيق", "Business Application Owner", "MurasalatAppBusinessOwner" },
                    { new Guid("9d31ddea-ba5f-47e2-8dd8-1ad06cd9e6b4"), "صاحب التطبيق", "Business Application Owner", "ERPAppBusinessOwner" },
                    { new Guid("43bbf81f-707a-4234-8948-adb344d0c5ff"), "صاحب التطبيق", "Business Application Owner", "OpenTextAppBusinessOwner" },
                    { new Guid("1f91bf63-6ada-4e16-885f-8912b4969ca2"), "صاحب التطبيق", "Business Application Owner", "NEPRASAppBusinessOwner" },
                    { new Guid("b47dbfb4-63f6-4117-ac25-fa9618d0afd9"), "صاحب التطبيق", "Business Application Owner", "AfsahAppBusinessOwner" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0b0cacf9-32f3-473f-93e1-894b36f76660"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1f116480-f475-4055-8f3a-17282bb12b57"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1f91bf63-6ada-4e16-885f-8912b4969ca2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("43bbf81f-707a-4234-8948-adb344d0c5ff"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("848c796b-bede-4503-9760-0800ca11a9f9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9d31ddea-ba5f-47e2-8dd8-1ad06cd9e6b4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b47dbfb4-63f6-4117-ac25-fa9618d0afd9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e9e8f51a-3e69-44b1-989d-06b4b8928bc5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fadabdab-032f-4bc3-a6d5-afc7beae7a65"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fec12e98-1122-4bc2-bceb-2e45934d91e7"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0ff9ab29-b9ae-4550-b012-d10c5757ffc5"),
                column: "NameAr",
                value: "إدارة محتوى العلامة التجارية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("659aaaff-b53a-4283-b1f9-1f618f502336"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "رئيس قسم إدارة محتوى العلامة التجارية", "Brand Content Management Section Head" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f07cd37d-b0d2-42a7-9959-5b8859f6c7ec"),
                column: "NameAr",
                value: "مسؤول إدارة محتوى العلامة التجارية");
        }
    }
}
