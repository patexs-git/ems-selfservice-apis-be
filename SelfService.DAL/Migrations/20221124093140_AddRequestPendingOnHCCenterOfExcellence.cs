using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRequestPendingOnHCCenterOfExcellence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("c78fd805-dd7f-4e4d-a972-2ce117960dcf"), "مدير قسم مراقبة العمليات التشغيلية", "Operational Oversight Section Manager", "OperationalOversightSectionManager" },
                    { new Guid("9bc8844d-5a09-41a1-8629-b7fcf453a885"), "مجموعة مراقبة العمليات", "Operational Oversight", "OperationalOversight" },
                    { new Guid("08ca1a01-b930-475d-89e8-b86adce0ba81"), "مجموعة التحليل والتقارير", "Analytics and Reporting", "AnalyticsReporting" },
                    { new Guid("f91d54b8-9567-4c0c-986c-a489cf07292c"), "مركز التميز لرأس المال البشري", "HC Center of Excellence", "HCCenterOfExcellence" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("08ca1a01-b930-475d-89e8-b86adce0ba81"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9bc8844d-5a09-41a1-8629-b7fcf453a885"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c78fd805-dd7f-4e4d-a972-2ce117960dcf"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f91d54b8-9567-4c0c-986c-a489cf07292c"));
        }
    }
}
